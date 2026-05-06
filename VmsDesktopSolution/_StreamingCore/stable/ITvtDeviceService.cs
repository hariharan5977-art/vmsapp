using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using Microsoft.Extensions.Logging;
using TvtBridge.Helpers;
using TvtBridge.Models;
using DevSdkByCS;

namespace TvtBridge.Services
{
    public record SessionInfo(long Handle, string IpAddress, int Port, string Username, string Password, DateTime CreatedAt, int ChannelCount, string DeviceType, string CloudId = "");

    public interface ITvtDeviceService
    {
        Task<(bool Success, string SessionId, string Message, int ChannelCount)> LoginAsync(string ipAddress, int port, string username, string password, int timeout = 5000, bool forceFresh = false, string cloudId = "");
        Task<(bool Success, string Message)> LogoutAsync(string sessionId);
        Task<DeviceInfo?> GetDeviceInfoAsync(string sessionId);
        Task<List<LanDeviceInfo>> DiscoverDevicesAsync(int timeoutSeconds, List<SavedDevice>? savedDevices = null);
        Task<bool> SyncDeviceNameAndChannelsAsync(string deviceId);
        SessionInfo? GetSessionInfo(string sessionId);
        TvtBridge.Models.StorageInfo? GetStorageInfo(string sessionId);
        List<ChannelInfo> GetChannelList(string sessionId);
    }

    public class TvtDeviceService : ITvtDeviceService
    {
        private readonly ILogger<TvtDeviceService> _logger;
        private readonly ConcurrentDictionary<string, SessionInfo> _sessions = new();
        private readonly TvtBridge.Config.TvtSdkManager _sdkManager;
        private readonly ITvtAlarmService _alarmService;
        private readonly IDeviceManager _deviceManager; // Added

        // Connection Pooling: Reuse sessions for same device credentials
        private readonly ConcurrentDictionary<string, (SessionInfo Session, DateTime LastUsed, int UseCount)> _sessionPool = new();
        private readonly TimeSpan _sessionTimeout = TimeSpan.FromMinutes(30); // Keep sessions alive for 30 minutes
        private readonly int _maxPoolSize = 10; // Maximum pooled sessions per device

        public SessionInfo? GetSessionInfo(string sessionId) => _sessions.TryGetValue(sessionId, out var s) ? s : null;

        public TvtBridge.Models.StorageInfo? GetStorageInfo(string sessionId)
        {
            if (!_sessions.TryGetValue(sessionId, out var session)) return null;
            return GetStorage(session.Handle);
        }

        public List<ChannelInfo> GetChannelList(string sessionId)
        {
            if (!_sessions.TryGetValue(sessionId, out var session)) return new List<ChannelInfo>();
            return ProbeChannels(session);
        }

        public TvtDeviceService(ILogger<TvtDeviceService> logger, TvtBridge.Config.TvtSdkManager sdkManager, ITvtAlarmService alarmService, IDeviceManager deviceManager)
        {
            _logger = logger;
            _sdkManager = sdkManager;
            _alarmService = alarmService;
            _deviceManager = deviceManager; // Assigned

            // Start background tasks
            Task.Run(async () =>
            {
                while (true)
                {
                    try 
                    {
                        await Task.Delay(TimeSpan.FromSeconds(15)); // Check status every 15 seconds
                        await CheckAllDevicesStatusAsync();
                        CleanupExpiredSessions();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[Background] Error in TvtDeviceService worker");
                    }
                }
            });
        }

        private DateTime _lastStatusCheck = DateTime.MinValue;
        private readonly SemaphoreSlim _probeSemaphore = new(5); // Limit concurrent background probes to 5

        private async Task CheckAllDevicesStatusAsync()
        {
            // Only check status every 15 seconds for more responsive channel mapping
            if (DateTime.UtcNow - _lastStatusCheck < TimeSpan.FromSeconds(15)) return;
            _lastStatusCheck = DateTime.UtcNow;

            _logger.LogInformation("[StatusCheck] Starting optimized background device status update...");
            var devices = _deviceManager.GetAll()?.Where(d => d != null).ToList() ?? new();

            // Run in parallel but with a limit to avoid saturating the SDK/Network
            await Task.WhenAll(devices.Select(async dev => {
                if (dev == null || string.IsNullOrEmpty(dev.IpAddress)) return;
                
                await _probeSemaphore.WaitAsync();
                try
                {
                    await Task.Run(() => {
                        try {
                            // Fast path for established sessions
                            string connectionKey = $"{dev.IpAddress}:{dev.Port}:{dev.Username ?? ""}";
                            bool isOnline = dev.Status?.ToLower() == "online";
                            if (isOnline && _sessionPool.TryGetValue(connectionKey, out var pooled) && TestSessionAlive(pooled.Session.Handle))
                                return;

                            // PROBE LOGIC: If offline and no Cloud ID, we NEED to try the primary port at least
                            bool skipProbe = !string.IsNullOrEmpty(dev.CloudId);
                            if (!skipProbe && (dev.Type == "camera" || dev.Port == 554 || dev.Port == 80 || dev.Port == 9008))
                            {
                                using (var tcp = new System.Net.Sockets.TcpClient())
                                {
                                    var ar = tcp.BeginConnect(dev.IpAddress, dev.Port == 0 ? 80 : (int)dev.Port, null, null);
                                    if (!ar.AsyncWaitHandle.WaitOne(800)) return; // 0.8s ping timeout 
                                    else { tcp.EndConnect(ar); }
                                }
                            }

                            // Try a quick SDK probe
                            var info = new NET_SDK_DEVICEINFO();
                            int handle = -1;
                            
                            if (!string.IsNullOrEmpty(dev.CloudId))
                                handle = DevSdkHelper.NET_SDK_LoginEx(dev.IpAddress, (ushort)dev.Port, dev.Username, dev.Password ?? "", ref info, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT, dev.CloudId);
                            
                            if (handle <= 0)
                                handle = DevSdkHelper.NET_SDK_Login(dev.IpAddress, (ushort)dev.Port, dev.Username, dev.Password ?? "", ref info);

                            if (handle > 0)
                            {
                                bool changedLocal = false;
                                if (!isOnline) { dev.Status = "online"; changedLocal = true; }
                                
                                // AUTO-SYC/AUTO-STORAGE: Only for NVRs or if channels/storage missing
                                bool isNvrStatus = dev.Type?.ToLower() == "nvr" || dev.Type?.ToLower() == "dvr";
                                
                                // 1. Storage Sync
                                bool needsStorage = dev.Storage == null || dev.Storage.TotalCapacityBytes <= 0 || (DateTime.UtcNow - dev.UpdatedAt > TimeSpan.FromMinutes(30));
                                if (isNvrStatus && needsStorage)
                                {
                                    try {
                                        var storage = GetStorage(handle);
                                        if (storage != null && storage.TotalCapacityBytes > 0)
                                        {
                                            dev.Storage = storage;
                                            changedLocal = true;
                                        }
                                    } catch { }
                                }

                                // 2. Channel Sync (reuse handle) - Sync if list is empty or if it contains multiple 0 IDs (discovery failure)
                                bool needsSync = dev.ChannelsList == null || dev.ChannelsList.Count == 0 || 
                                                 (dev.ChannelsList.Count > 1 && dev.ChannelsList.All(c => c.ChannelIndex == 0));
                                
                                if (needsSync)
                                {
                                    try {
                                        _logger.LogInformation($"[StatusCheck] Auto-syncing channels for {dev.Name} (found {info.videoInputNum} channels in SDK Info)");
                                        
                                        // Positional record requires all non-default fields
                                        var session = new SessionInfo(
                                            (long)handle, 
                                            dev.IpAddress, 
                                            dev.Port, 
                                            dev.Username ?? "admin", 
                                            dev.Password ?? "", 
                                            DateTime.UtcNow, 
                                            (int)info.videoInputNum, 
                                            dev.Type ?? "nvr", 
                                            dev.CloudId ?? ""
                                        );

                                        var channels = ProbeChannels(session);

                                        if (channels != null && channels.Count > 0)
                                        {
                                            dev.ChannelsList = channels;
                                            dev.Channels = channels.Count;
                                            changedLocal = true;
                                        }
                                    } catch (Exception ex) {
                                        _logger.LogWarning($"[StatusCheck] Error auto-syncing channels for {dev.Name}: {ex.Message}");
                                    }
                                }

                                if (changedLocal) _deviceManager.Update(dev.Id, dev);
                                DevSdkHelper.NET_SDK_Logout(handle);
                            }
                            else if (isOnline)
                            {
                                dev.Status = "offline";
                                _deviceManager.Update(dev.Id, dev);
                            }
                        }
                        catch { }
                    });
                }
                finally
                {
                    _probeSemaphore.Release();
                }
            }));
        }


        public async Task<(bool Success, string SessionId, string Message, int ChannelCount)> LoginAsync(
            string ipAddress, int port, string username, string password, int timeout = 5000, bool forceFresh = false, string cloudId = "")
        {
            return await Task.Run(() =>
            {
                try
                {
                    // Create connection key for pooling
                    string connectionKey = $"{ipAddress}:{port}:{username}";

                    // Check for existing pooled session
                    if (!forceFresh && _sessionPool.TryGetValue(connectionKey, out var pooledSession))
                    {
                        // Check if session is still valid and not timed out
                        if (DateTime.UtcNow - pooledSession.LastUsed < _sessionTimeout)
                        {
                            // Test if session is still alive
                            if (TestSessionAlive(pooledSession.Session.Handle))
                            {
                                _logger.LogInformation($"[Login] Reusing pooled session for {connectionKey}");

                                // Update last used time and increment use count
                                _sessionPool[connectionKey] = (pooledSession.Session, DateTime.UtcNow, pooledSession.UseCount + 1);

                                // Create new session ID for this login
                                var sessionId = Guid.NewGuid().ToString();
                                _sessions[sessionId] = pooledSession.Session;
                                
                                // Ensure alarm channel is active for this session
                                _alarmService.StartListening(pooledSession.Session.Handle, sessionId);

                                return (true, sessionId, "Login successful (from pool)", pooledSession.Session.ChannelCount);
                            }
                            else
                            {
                                // Session is dead, remove from pool
                                _sessionPool.TryRemove(connectionKey, out _);
                                _logger.LogWarning($"[Login] Pooled session for {connectionKey} is dead, creating new one");
                            }
                        }
                        else
                        {
                            // Session timed out, remove from pool
                            _sessionPool.TryRemove(connectionKey, out _);
                            _logger.LogInformation($"[Login] Pooled session for {connectionKey} timed out, creating new one");
                        }
                    }

                    _sdkManager.EnsureInitializedAsync().GetAwaiter().GetResult();
                    var deviceInfo = new NET_SDK_DEVICEINFO();
                    int loginResult = -1;

                    if (!string.IsNullOrEmpty(cloudId))
                    {
                        // Prioritize P2P/NAT login
                        _logger.LogInformation($"[Login] P2P/NAT login using Cloud ID: {cloudId} for {ipAddress}...");
                        loginResult = DevSdkHelper.NET_SDK_LoginEx(ipAddress, (ushort)port, username, password, ref deviceInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT, cloudId);
                    }

                    if (loginResult <= 0)
                    {
                        // Fallback/Direct TCP login
                        _logger.LogInformation($"[Login] Direct TCP login to {ipAddress}:{port} as {username}...");
                        loginResult = DevSdkHelper.NET_SDK_Login(ipAddress, (ushort)port, username, password, ref deviceInfo);
                    }

                    // Fallback logic for common SDK ports if connection fails (Error 7: Send error, 8: Recv error, 9: Timeout, 495: Network fail)
                    if (loginResult <= 0)
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        bool isNetworkErr = (err == 7 || err == 8 || err == 9 || err == 495 || err == 10 || err == 1);
                        
                        if (isNetworkErr)
                        {
                            // Try 6036 first (Most common TVT SDK port)
                            if (port != 6036) 
                            {
                                _logger.LogInformation($"[Login] Connection failed with error {err}. Trying primary SDK port 6036...");
                                loginResult = DevSdkHelper.NET_SDK_Login(ipAddress, 6036, username, password, ref deviceInfo);
                            }

                            // Try 80 (HTTP/SDK fallback)
                            if (loginResult <= 0 && port != 80)
                            {
                                _logger.LogInformation($"[Login] Port 6036 failed. Trying fallback port 80...");
                                loginResult = DevSdkHelper.NET_SDK_Login(ipAddress, 80, username, password, ref deviceInfo);
                            }

                            // Try 9000 (Alternative SDK port)
                            if (loginResult <= 0 && port != 9000)
                            {
                                _logger.LogInformation($"[Login] Port 80 failed. Trying fallback port 9000...");
                                loginResult = DevSdkHelper.NET_SDK_Login(ipAddress, 9000, username, password, ref deviceInfo);
                            }

                            // Try 8000 (Common NVR port)
                            if (loginResult <= 0 && port != 8000)
                            {
                                _logger.LogInformation($"[Login] Port 9000 failed. Trying fallback port 8000...");
                                loginResult = DevSdkHelper.NET_SDK_Login(ipAddress, 8000, username, password, ref deviceInfo);
                            }
                        }
                    }

                    if (loginResult > 0)
                    {
                        var sessionId = Guid.NewGuid().ToString();
                        int channelCount = (int)deviceInfo.localVideoInputNum;

                        // Debug log removed or used logger

                        if (channelCount <= 0 && deviceInfo.videoInputNum > 0)
                        {
                            channelCount = (int)deviceInfo.videoInputNum;
                        }

                        if (channelCount <= 0)
                        {
                            _logger.LogWarning("[Login] SDK reported 0 channels. Defaulting to 32.");
                            channelCount = 32;
                        }

                        string devType = "nvr";
                        try {
                            var savedDev = _deviceManager.GetAll().FirstOrDefault(d => d.IpAddress == ipAddress);
                            if (savedDev != null && !string.IsNullOrEmpty(savedDev.Type)) devType = savedDev.Type;
                        } catch {}

                        string sn = deviceInfo.szSN != null ? Encoding.UTF8.GetString(deviceInfo.szSN).TrimEnd('\0').Trim() : "";
                        var session = new SessionInfo(loginResult, ipAddress, port, username, password, DateTime.UtcNow, channelCount, devType, sn);
                        _sessions[sessionId] = session;

                        // Start listening for alarms
                        _alarmService.StartListening(loginResult, sessionId);

                        // Add to pool if pool isn't full
                        if (_sessionPool.Count < _maxPoolSize)
                        {
                            _sessionPool[connectionKey] = (session, DateTime.UtcNow, 1);
                            _logger.LogInformation($"[Login] Added session to pool for {connectionKey}");
                        }

                        _logger.LogInformation($"[Login] Success! Session: {sessionId}, Valid Channels: {channelCount}");
                        return (true, sessionId, "Login successful", channelCount);
                    }
                    else
                    {
                        uint err = DevSdkHelper.NET_SDK_GetLastError();
                        _logger.LogError($"[Login] Failed. Error: {err}");
                        return (false, "", $"Login failed with error {err}", 0);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[Login] Exception occurred");
                    return (false, "", ex.Message, 0);
                }
            });
        }

        public async Task<(bool Success, string Message)> LogoutAsync(string sessionId)
        {
            return await Task.Run(() =>
            {
                if (_sessions.TryRemove(sessionId, out var session))
                {
                    // Check if this session is pooled and still in use
                    string connectionKey = $"{session.IpAddress}:{session.Port}:{session.Username}";
                    if (_sessionPool.TryGetValue(connectionKey, out var pooledSession))
                    {
                        // If use count > 1, just decrement and keep the session alive
                        if (pooledSession.UseCount > 1)
                        {
                            _sessionPool[connectionKey] = (pooledSession.Session, pooledSession.LastUsed, pooledSession.UseCount - 1);
                            _logger.LogInformation($"[Logout] Session {sessionId} returned to pool (use count: {pooledSession.UseCount - 1})");
                            return (true, "Session returned to pool");
                        }
                        else
                        {
                            // Last use, remove from pool and actually logout
                            _sessionPool.TryRemove(connectionKey, out _);
                        }
                    }

                    // Actually logout from SDK
                    DevSdkHelper.NET_SDK_Logout((int)session.Handle);
                    _logger.LogInformation($"[Logout] Session {sessionId} fully logged out.");
                    return (true, "Logged out");
                }
                return (false, "Session not found");
            });
        }

        // Add session cleanup method
        public void CleanupExpiredSessions()
        {
            var expiredKeys = _sessionPool.Where(kvp => DateTime.UtcNow - kvp.Value.LastUsed > _sessionTimeout)
                                          .Select(kvp => kvp.Key)
                                          .ToList();

            foreach (var key in expiredKeys)
            {
                if (_sessionPool.TryRemove(key, out var session))
                {
                    _logger.LogInformation($"Cleaning up expired pooled session for {key}");
                    try
                    {
                        DevSdkHelper.NET_SDK_Logout((int)session.Session.Handle);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"Error logging out expired session for {key}");
                    }
                }
            }
        }

        private bool TestSessionAlive(long handle)
        {
            try
            {
                // Try a lightweight SDK call to test if session is alive
                // Using GetDeviceInfo as it's relatively lightweight
                var deviceInfo = new NET_SDK_DEVICEINFO();
                bool result = DevSdkHelper.NET_SDK_GetDeviceInfo((int)handle, ref deviceInfo);
                return result;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SyncDeviceNameAndChannelsAsync(string deviceId)
        {
            var device = _deviceManager.GetById(deviceId);
            if (device == null) return false;

            _logger.LogInformation($"[Sync] Starting sync for device {device.Name} ({device.IpAddress})");

            var loginRes = await LoginAsync(device.IpAddress, device.Port, device.Username, device.Password, 5000, true, device.CloudId);
            if (!loginRes.Success)
            {
                _logger.LogWarning($"[Sync] Failed to login for sync: {loginRes.Message}");
                return false;
            }

            try
            {
                var session = GetSessionInfo(loginRes.SessionId);
                if (session == null) return false;

                // 1. Get Real Name and Serial Number
                var sdkInfo = new NET_SDK_DEVICEINFO();
                if (DevSdkHelper.NET_SDK_GetDeviceInfo((int)session.Handle, ref sdkInfo))
                {
                    string realName = Encoding.Default.GetString(sdkInfo.deviceName).TrimEnd('\0').Trim();
                    if (!string.IsNullOrWhiteSpace(realName) && realName != device.Name)
                    {
                        _logger.LogInformation($"[Sync] Name update: {device.Name} -> {realName}");
                        device.Name = realName;
                    }

                    // Extract Serial Number
                    string serial = Encoding.UTF8.GetString(sdkInfo.szSN).TrimEnd('\0').Trim();
                    if (!string.IsNullOrEmpty(serial) && serial != device.CloudId)
                    {
                        _logger.LogInformation($"[Sync] Serial update: Found {serial}");
                        device.CloudId = serial;
                    }
                    
                    // Also update Model/Firmware if available
                    device.Model = Encoding.Default.GetString(sdkInfo.deviceProduct).TrimEnd('\0').Trim();
                    device.Firmware = Encoding.Default.GetString(sdkInfo.firmwareVersion).TrimEnd('\0').Trim();
                }

                // 2. Get Channels
                var channels = GetChannelList(loginRes.SessionId);
                if (channels != null && channels.Count > 0)
                {
                    _logger.LogInformation($"[Sync] Updating {channels.Count} channels for {device.Name}");
                    device.ChannelsList = channels;
                    device.Channels = channels.Count;
                }

                device.UpdatedAt = DateTime.UtcNow;
                device.Status = "online";
                _deviceManager.Update(device.Id, device);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Sync] Error syncing device {deviceId}");
                return false;
            }
            finally
            {
                await LogoutAsync(loginRes.SessionId);
            }
        }

        public async Task<DeviceInfo?> GetDeviceInfoAsync(string sessionId)
        {
            return await Task.Run(() =>
            {
                var session = GetSessionInfo(sessionId);
                if (session == null) return null;

                var sdkInfo = new NET_SDK_DEVICEINFO();
                bool ret = DevSdkHelper.NET_SDK_GetDeviceInfo((int)session.Handle, ref sdkInfo);

                string devName = ret ? Encoding.Default.GetString(sdkInfo.deviceName).TrimEnd('\0').Trim() : "TVT Device";
                string serialNum = ret ? Encoding.UTF8.GetString(sdkInfo.szSN).TrimEnd('\0').Trim() : "";
                string firmware = ret ? Encoding.UTF8.GetString(sdkInfo.firmwareVersion).TrimEnd('\0').Trim() : "1.0.0";

                // 2. Discover Active Channels (Strict Filter)
                var channels = ProbeChannels(session);

                // 3. Get Storage (Strict Raw Logging)
                var storage = GetStorage(session.Handle);

                return new DeviceInfo
                {
                    DeviceId = sessionId,
                    DeviceName = devName,
                    SerialNumber = serialNum,
                    FirmwareVersion = firmware,
                    DeviceType = session.DeviceType,
                    ChannelCount = session.ChannelCount,
                    Channels = channels,
                    Storage = storage
                };
            });
        }

    private List<LanDeviceInfo> _discoveredDevices = new();
    private IPTool_SearchDataCallBackEx? _searchCallback;
    private IPTool_SearchDataCallBack? _searchCallbackOld;

    public async Task<List<LanDeviceInfo>> DiscoverDevicesAsync(int timeoutSeconds, List<SavedDevice>? savedDevices = null)
    {
        _discoveredDevices.Clear();

        // 1. Run TVT SDK callback discovery in parallel
        _searchCallback = new IPTool_SearchDataCallBackEx(OnDeviceDiscovered);
        _searchCallbackOld = new IPTool_SearchDataCallBack((h, ip, o, x, p, n) => { });
        uint sdkHandle = 0;
        try { sdkHandle = DevSdkHelper.NET_SDK_DiscoverDeviceStart(_searchCallbackOld, _searchCallback, IntPtr.Zero, 0xFFFFFFFF, 255); } catch { }
        _logger.LogInformation($"[Discover] SDK handle={sdkHandle}. Starting UDP + TCP subnet scan...");

        // 2. UDP broadcast probe (for devices that respond to it)
        var udpTask = Task.Run(() => UdpBroadcastScan(timeoutSeconds));

        // 3. TCP subnet port scan (finds devices that didn't respond to UDP)
        var tcpTask = TcpSubnetScanAsync(timeoutSeconds);

        await Task.WhenAll(udpTask, tcpTask);

        if (sdkHandle != 0) try { DevSdkHelper.NET_SDK_DiscoverDeviceStop(sdkHandle); } catch { }

        // 4. Cross-reference with saved devices list
        if (savedDevices != null && savedDevices.Count > 0)
        {
            lock (_discoveredDevices)
            {
                foreach (var d in _discoveredDevices)
                {
                    var saved = savedDevices.FirstOrDefault(s =>
                        s.IpAddress.Equals(d.IpAddress, StringComparison.OrdinalIgnoreCase));
                    if (saved != null)
                    {
                        d.IsSaved = true;
                        d.SavedName = saved.Name;
                    }
                }
            }
        }

        _logger.LogInformation($"[Discover] Complete. Found {_discoveredDevices.Count} devices.");
        return _discoveredDevices.ToList();
    }

    /// <summary>
    /// Scans the local subnet in parallel for hosts that have camera/NVR ports open.
    /// Ports: 6036 (TVT NVR SDK), 9008 (TVT IPC SDK), 8000 (Hikvision), 37777 (Dahua).
    /// After TCP confirms a port is open, sends a TVT UDP unicast to get real device name/model.
    /// </summary>
    private async Task TcpSubnetScanAsync(int timeoutSeconds)
    {
        // Map: probePort -> (sdkPort, deviceType, defaultChannels)
        var portMap = new Dictionary<int, (int sdkPort, string type, int channels)>
        {
            { 6036,  (6036,  "NVR",      16) },
            { 9008,  (9008,  "IPC",       1) },
            { 8000,  (8000,  "Hikvision", 1) },
            { 37777, (37777, "Dahua NVR",16) },
        };
        int[] cameraPorts = portMap.Keys.ToArray();

        // Discover local subnets
        var localIps = new List<(byte[] ip, byte[] mask)>();
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up) continue;
                foreach (var addr in nic.GetIPProperties().UnicastAddresses)
                {
                    if (addr.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                    localIps.Add((addr.Address.GetAddressBytes(), addr.IPv4Mask.GetAddressBytes()));
                }
            }
        }
        catch { }

        var semaphore = new SemaphoreSlim(80);
        var tasks = new List<Task>();
        var connectTimeout = Math.Min(timeoutSeconds * 1000 / 2, 1000);

        foreach (var (localIp, mask) in localIps)
        {
            if (localIp[0] == 127) continue;
            if (localIp[0] == 169 && localIp[1] == 254) continue;

            var network = new byte[4];
            for (int i = 0; i < 4; i++) network[i] = (byte)(localIp[i] & mask[i]);

            int hostBits = 0;
            foreach (var mb in mask) for (int b = 0; b < 8; b++) if ((mb & (1 << b)) == 0) hostBits++;
            if (hostBits > 8) hostBits = 8;
            int hostCount = (1 << hostBits) - 2;

            _logger.LogInformation($"[Discover] Scanning {new IPAddress(network)}/{32-hostBits} ({hostCount} hosts, ports {string.Join(",",cameraPorts)})");

            for (int h = 1; h <= hostCount; h++)
            {
                var hostNum = h;
                var baseNet = (byte[])network.Clone();
                tasks.Add(Task.Run(async () =>
                {
                    var ipBytes = (byte[])baseNet.Clone();
                    ipBytes[3] = (byte)hostNum;
                    string candidateIp = new IPAddress(ipBytes).ToString();
                    if (candidateIp == new IPAddress(localIp).ToString()) return;

                    await semaphore.WaitAsync();
                    try
                    {
                        foreach (int probePort in cameraPorts)
                        {
                            try
                            {
                                using var tcp = new TcpClient();
                                var connectTask = tcp.ConnectAsync(candidateIp, probePort);
                                if (await Task.WhenAny(connectTask, Task.Delay(connectTimeout)) == connectTask && tcp.Connected)
                                {
                                    _logger.LogInformation($"[Discover] TCP open: {candidateIp}:{probePort}");
                                    var (sdkPort, devType, channels) = portMap[probePort];

                                    // Try to get real device name/MAC via TVT UDP unicast
                                    var (devName, mac, model) = await GetDeviceInfoViaUdp(candidateIp, probePort, 600);
                                    if (string.IsNullOrWhiteSpace(devName))
                                        devName = $"{devType} @ {candidateIp}";
                                    if (string.IsNullOrWhiteSpace(model))
                                        model = devType;

                                    var info = new LanDeviceInfo
                                    {
                                        IpAddress = candidateIp,
                                        Port = sdkPort,
                                        HttpPort = 80,
                                        DeviceType = model,
                                        DeviceName = devName,
                                        MacAddress = mac,
                                        ChannelCount = channels
                                    };
                                    lock (_discoveredDevices)
                                    {
                                        if (!_discoveredDevices.Any(d => d.IpAddress == candidateIp))
                                            _discoveredDevices.Add(info);
                                    }
                                    break;
                                }
                            }
                            catch { }
                        }
                    }
                    finally { semaphore.Release(); }
                }));
            }
        }

        await Task.WhenAll(tasks);
    }

    /// <summary>
    /// Sends the TVT SDK discovery probe as UDP unicast to a known device IP/port
    /// and waits for the response packet which contains device name, model and MAC.
    /// TVT devices respond to port 3000 regardless of their SDK port.
    /// </summary>
    private async Task<(string name, string mac, string model)> GetDeviceInfoViaUdp(string ip, int sdkPort, int timeoutMs)
    {
        try
        {
            // TVT SDK UDP discovery probe ("DVR\0" magic + 16 zero bytes)
            byte[] probe = new byte[]
            {
                0x44, 0x56, 0x52, 0x00,
                0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00,
                0x00, 0x00, 0x00, 0x00
            };

            using var udp = new UdpClient();
            udp.Client.ReceiveTimeout = timeoutMs;
            udp.EnableBroadcast = true;

            // TVT devices listen on port 3000 for discovery even if their SDK port differs
            var target = new IPEndPoint(IPAddress.Parse(ip), 3000);
            await udp.SendAsync(probe, probe.Length, target);

            var cts = new CancellationTokenSource(timeoutMs);
            try
            {
                var result = await udp.ReceiveAsync(cts.Token);
                return ParseTvtUdpResponse(result.Buffer);
            }
            catch { }
        }
        catch { }
        return (string.Empty, string.Empty, string.Empty);
    }

    /// <summary>
    /// Parses a TVT UDP discovery response packet.
    /// Layout (based on reverse-engineering IPScan & SEARCHED_DEVICE_INFO struct):
    ///  [0-3]   magic (DVR\0)
    ///  [4-7]   IP (uint32 little-endian)
    ///  [8-9]   SDK port (uint16 LE)
    ///  [10-11] HTTP port (uint16 LE)
    ///  [12-17] MAC (6 bytes)
    ///  [18-81] Device Name (64 bytes, null-terminated)
    ///  [82-97] Device Type (16 bytes)
    ///  [98-129] Product Model (32 bytes)
    ///  [130+] more fields
    /// </summary>
    private (string name, string mac, string model) ParseTvtUdpResponse(byte[] data)
    {
        try
        {
            if (data.Length < 18) return (string.Empty, string.Empty, string.Empty);

            string mac = string.Empty;
            if (data.Length >= 18)
                mac = string.Join(":", data.Skip(12).Take(6).Select(b => b.ToString("X2")));

            string name = string.Empty;
            if (data.Length >= 82)
                name = Encoding.ASCII.GetString(data, 18, 64).Split('\0')[0].Trim();
            else if (data.Length > 18)
                name = Encoding.ASCII.GetString(data, 18, data.Length - 18).Split('\0')[0].Trim();

            string model = string.Empty;
            if (data.Length >= 98)
                model = Encoding.ASCII.GetString(data, 82, 16).Split('\0')[0].Trim();
            if (string.IsNullOrWhiteSpace(model) && data.Length >= 130)
                model = Encoding.ASCII.GetString(data, 98, 32).Split('\0')[0].Trim();

            return (name, mac, model);
        }
        catch { return (string.Empty, string.Empty, string.Empty); }
    }


    /// <summary>
    /// Sends a raw UDP broadcast on the TVT/H.264DVR discovery port (3000).
    /// Devices respond with a packet whose payload contains their IP, MAC, ports and device info.
    /// This is the same protocol used by TVT's own IPScan.exe tool.
    /// </summary>
    private void UdpBroadcastScan(int timeoutSeconds)
    {
        // TVT SDK discovery probe packet (20 bytes) - matches IPScan broadcast
        byte[] probe = new byte[] {
            0x44, 0x56, 0x52, 0x00,  // DVR\0 header magic
            0x00, 0x00, 0x00, 0x00,  // Reserved
            0x00, 0x00, 0x00, 0x00,  // Reserved
            0x00, 0x00, 0x00, 0x00,  // Reserved
            0x00, 0x00, 0x00, 0x00   // Reserved
        };

        // Also try a second known probe variant for broader compatibility
        byte[] probe2 = new byte[] {
            0xFF, 0xFF, 0xFF, 0xFF,
            0x00, 0x00, 0x00, 0x00,
            0x44, 0x56, 0x52, 0x00,
            0x00, 0x00, 0x00, 0x00,
        };

        var receiveBuffer = new byte[1500];
        var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);

        // Get all local network interfaces to broadcast on each subnet
        var broadcastAddresses = new HashSet<string> { "255.255.255.255" };
        try
        {
            foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus != OperationalStatus.Up) continue;
                foreach (var addr in nic.GetIPProperties().UnicastAddresses)
                {
                    if (addr.Address.AddressFamily != AddressFamily.InterNetwork) continue;
                    var ip = addr.Address.GetAddressBytes();
                    var mask = addr.IPv4Mask.GetAddressBytes();
                    var bcast = new byte[4];
                    for (int i = 0; i < 4; i++) bcast[i] = (byte)(ip[i] | ~mask[i]);
                    broadcastAddresses.Add(new IPAddress(bcast).ToString());
                }
            }
        }
        catch (Exception ex) { _logger.LogWarning($"[Discover] Could not enumerate NICs: {ex.Message}"); }

        _logger.LogInformation($"[Discover] Broadcasting to: {string.Join(", ", broadcastAddresses)}");

        using var udp = new UdpClient();
        udp.EnableBroadcast = true;
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, 0));
        udp.Client.ReceiveTimeout = 500;

        // Broadcast the probe packets
        foreach (var bcastAddr in broadcastAddresses)
        {
            try
            {
                var ep = new IPEndPoint(IPAddress.Parse(bcastAddr), 3000);
                udp.Send(probe, probe.Length, ep);
                udp.Send(probe2, probe2.Length, ep);

                // Also try port 9000 (some cameras use alternate port)
                var ep9 = new IPEndPoint(IPAddress.Parse(bcastAddr), 9000);
                udp.Send(probe, probe.Length, ep9);
            }
            catch { }
        }

        // Listen for responses until timeout
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                var remote = new IPEndPoint(IPAddress.Any, 0);
                var data = udp.Receive(ref remote);
                if (data.Length >= 4)
                {
                    ParseUdpResponse(data, remote.Address.ToString());
                }
            }
            catch (SocketException) { /* timeout, keep looping */ }
            catch { break; }
        }
    }

    private void ParseUdpResponse(byte[] data, string sourceIp)
    {
        try
        {
            // Skip if already added
            lock (_discoveredDevices)
            {
                if (_discoveredDevices.Any(d => d.IpAddress == sourceIp)) return;
            }

            string ip = sourceIp;
            int port = 6036;
            int httpPort = 80;
            string mac = string.Empty;
            string devName = string.Empty;
            string serial = string.Empty;
            string devType = "DVR/NVR";
            int channels = 0;

            // TVT response packet layout (if at least 28 bytes):
            // [0-3]  magic
            // [4-7]  IP address (big-endian uint32)
            // [8-9]  SDK port (little-endian uint16)
            // [10-11] HTTP port
            // [12-17] MAC address (6 bytes)
            // [18+] device name / type string
            if (data.Length >= 18)
            {
                // Try to parse IP from packet (may differ from UDP source)
                if (data.Length >= 8)
                {
                    uint rawIp = (uint)(data[4] | data[5] << 8 | data[6] << 16 | data[7] << 24);
                    if (rawIp != 0)
                    {
                        ip = new IPAddress(BitConverter.GetBytes(rawIp)).ToString();
                    }
                }
                if (data.Length >= 10)
                    port = (data[8] | data[9] << 8);
                if (port == 0 || port > 65535) port = 6036;

                if (data.Length >= 12)
                    httpPort = (data[10] | data[11] << 8);
                if (httpPort == 0 || httpPort > 65535) httpPort = 80;

                if (data.Length >= 18)
                {
                    mac = string.Join(":", data.Skip(12).Take(6).Select(b => b.ToString("X2")));
                }

                if (data.Length > 18)
                {
                    // Try to extract ASCII string from remaining bytes
                    devName = Encoding.ASCII.GetString(data, 18, Math.Min(32, data.Length - 18))
                                             .Replace("\0", "").Trim();
                }
            }

            var info = new LanDeviceInfo
            {
                IpAddress = ip,
                MacAddress = mac,
                Port = port,
                HttpPort = httpPort,
                SerialNumber = serial,
                DeviceName = string.IsNullOrWhiteSpace(devName) ? $"Device @ {ip}" : devName,
                Version = string.Empty,
                DeviceType = devType,
                ChannelCount = channels
            };

            lock (_discoveredDevices)
            {
                if (!_discoveredDevices.Any(d => d.IpAddress == ip || (!string.IsNullOrEmpty(mac) && d.MacAddress == mac)))
                {
                    _logger.LogInformation($"[Discover] UDP found device: IP={ip} MAC={mac} Port={port}");
                    _discoveredDevices.Add(info);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"[Discover] ParseUdpResponse error: {ex.Message}");
        }
    }

    private void OnDeviceDiscovered(IntPtr hwaddr, IntPtr szDevIP, int opt, ref SEARCHED_DEVICE_INFO pData, IntPtr pParam, string szRecvFromNIC)
    {
        try
        {
            string ip = Marshal.PtrToStringAnsi(szDevIP) ?? string.Empty;
            string mac = string.Empty;
            if (hwaddr != IntPtr.Zero)
            {
                byte[] macBytes = new byte[6];
                Marshal.Copy(hwaddr, macBytes, 0, 6);
                mac = string.Join(":", macBytes.Select(b => b.ToString("X2")));
            }

            string devName = Encoding.Default.GetString(pData.devName).TrimEnd('\0');
            string serial = Encoding.Default.GetString(pData.series).TrimEnd('\0');
            string ver = Encoding.Default.GetString(pData.szVersion).TrimEnd('\0');
            string model = Encoding.Default.GetString(pData.szproductModel).TrimEnd('\0');

            if (string.IsNullOrWhiteSpace(ip)) return;

            var info = new LanDeviceInfo
            {
                IpAddress = ip,
                MacAddress = mac,
                Port = pData.netport == 0 ? 6036 : pData.netport,
                HttpPort = pData.nHttpPort == 0 ? 80 : pData.nHttpPort,
                SerialNumber = serial,
                DeviceName = devName,
                Version = ver,
                DeviceType = model,
                ChannelCount = pData.nChannelCount
            };

            lock (_discoveredDevices)
            {
                if (!_discoveredDevices.Any(d => d.IpAddress == ip || (!string.IsNullOrEmpty(mac) && d.MacAddress == mac)))
                {
                    _discoveredDevices.Add(info);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"[DiscoverCB] Exception: {ex.Message}");
        }
    }

    private List<ChannelInfo> ProbeChannels(SessionInfo session)
{
    var list = new List<ChannelInfo>();

    // Try to get IPC List first (More robust for NVRs)
    var ipcList = GetIpcList((int)session.Handle);
    if (ipcList != null && ipcList.Count > 0)
    {
        _logger.LogInformation($"[Probe] Found {ipcList.Count} IPC devices via NET_SDK_GetDeviceIPCInfo.");

        // Create a dictionary for quick lookup of found channels
        var foundChannels = new Dictionary<int, NET_SDK_IPC_DEVICE_INFO>();
        foreach (var ipc in ipcList)
        {
            if (!foundChannels.ContainsKey(ipc.channel))
                foundChannels.Add(ipc.channel, ipc);
        }

        // Iterate through ALL possible channels for this device
        int maxChannels = session.ChannelCount > 0 ? session.ChannelCount : 32;

        for (int i = 0; i < maxChannels; i++)
        {
            // Always query the NVR for the definitive channel name first
            GetChannelName((int)session.Handle, i, out string nvrName);
            nvrName = nvrName?.Replace("\0", "")?.Trim() ?? "";

            if (foundChannels.TryGetValue(i, out var ipc))
            {
                // Existing configured IP camera channel
                bool isOnline = ipc.status == 1;

                // Priority: NVR Name -> IPC Internal Name -> Default
                string name = string.IsNullOrWhiteSpace(nvrName) 
                    ? Encoding.Default.GetString(ipc.szChlname).TrimEnd('\0') 
                    : nvrName;

                if (string.IsNullOrWhiteSpace(name)) name = $"Channel {i + 1}";

                string? rtsp = null;
                if (isOnline)
                {
                    rtsp = GetRtspUrl((int)session.Handle, i);
                    if (rtsp != null && (rtsp.Contains("://:") || rtsp.StartsWith("rtsp://:")))
                    {
                        rtsp = rtsp.Replace("rtsp://:", $"rtsp://{session.IpAddress}:");
                    }
                }

                list.Add(new ChannelInfo
                {
                    ChannelId = i,
                    ChannelIndex = i,
                    ChannelName = name,
                    Online = isOnline,
                    CameraType = "IP Camera",
                    RtspUrl = rtsp
                });

                _logger.LogDebug($"[Probe] IPC Ch {i} Added (Configured). Name='{name}', Status={ipc.status}, Online={isOnline}");
            }
            else
            {
                // Unconfigured IPC slot or Analog Channel fallback
                if (!string.IsNullOrWhiteSpace(nvrName))
                {
                    list.Add(new ChannelInfo
                    {
                        ChannelId = i,
                        ChannelIndex = i,
                        ChannelName = nvrName,
                        Online = false, // We check offline analog or unused IPC
                        CameraType = "IP Camera",
                        RtspUrl = null
                    });

                    _logger.LogDebug($"[Probe] Ch {i} Added (Offline/Named). Name='{nvrName}'");
                }
            }
        }

        return list;

    }

    // Fallback to legacy probe
    int maxProbe = session.ChannelCount > 0 ? session.ChannelCount : 64;
    // Debug log removed

    // Get Status Map
    int[]? channelStatuses = GetChannelStatuses((int)session.Handle, maxProbe);

    for (int i = 0; i < maxProbe; i++)
    {
        // 1. Check Status
        bool isStatusOnline = true;
        if (channelStatuses != null && i < channelStatuses.Length)
        {
            int status = channelStatuses[i];
            if (status == 0 || status == 2) isStatusOnline = false;
        }

        // 2. Check RTSP
        string? rtsp = GetRtspUrl((int)session.Handle, i);
        bool hasRtsp = !string.IsNullOrEmpty(rtsp);

        // 3. Combined Logic (Legacy strict)
        bool isOnline = hasRtsp;
        if (channelStatuses != null) isOnline = isStatusOnline && hasRtsp;

        // Name Check (Optional)
        GetChannelName((int)session.Handle, i, out string name);
        if (string.IsNullOrEmpty(name)) name = $"Channel {i + 1}";

        if (isOnline)
        {
            if (rtsp != null && (rtsp.Contains("://:") || rtsp.StartsWith("rtsp://:")))
            {
                rtsp = rtsp.Replace("rtsp://:", $"rtsp://{session.IpAddress}:");
            }

            list.Add(new ChannelInfo
            {
                ChannelId = i,
                ChannelName = name,
                Online = true,
                CameraType = "IP Camera",
                RtspUrl = rtsp
            });


             _logger.LogDebug($"[Probe] Ch {i} ADDED as ONLINE (Legacy)");
        }
    }
    return list;
}

private List<NET_SDK_IPC_DEVICE_INFO>? GetIpcList(int userId)
{
    try
    {
        int itemSize = Marshal.SizeOf(typeof(NET_SDK_IPC_DEVICE_INFO));
        int maxCount = 64;
        int bufferSize = itemSize * maxCount;
        IntPtr pBuf = Marshal.AllocHGlobal(bufferSize);
        int outCount = 0;

        bool ret = DevSdkHelper.NET_SDK_GetDeviceIPCInfo(userId, pBuf, bufferSize, ref outCount);
        if (!ret)
        {
            uint err = DevSdkHelper.NET_SDK_GetLastError();
             _logger.LogWarning($"[GetIpcList] Failed. Err={err}");
            Marshal.FreeHGlobal(pBuf);
            return null;
        }

        _logger.LogDebug($"[GetIpcList] Success. Count={outCount}");

        var list = new List<NET_SDK_IPC_DEVICE_INFO>();
        long ptrLong = pBuf.ToInt64();
        for (int i = 0; i < outCount; i++)
        {
            IntPtr currentPtr = new IntPtr(ptrLong + (i * itemSize));
            var info = Marshal.PtrToStructure<NET_SDK_IPC_DEVICE_INFO>(currentPtr);
            list.Add(info);
        }
        Marshal.FreeHGlobal(pBuf);
        return list;
    }
    catch (Exception ex)
    {
         _logger.LogError($"[GetIpcList] Exception: {ex.Message}");
        return null;
    }
}

private int[]? GetChannelStatuses(int userId, int maxChannels)
{
    try
    {
        int bufferSize = maxChannels * 4;
        IntPtr pStatus = Marshal.AllocHGlobal(bufferSize);
        int outCount = 0;

        bool ret = DevSdkHelper.NET_SDK_GetDeviceCHStatus(userId, pStatus, maxChannels, ref outCount);
        if (!ret)
        {
            Marshal.FreeHGlobal(pStatus);
            return null;
        }

        int count = outCount > 0 ? outCount : maxChannels;
        if (count > maxChannels) count = maxChannels; // Safety

        int[] statuses = new int[count];
        Marshal.Copy(pStatus, statuses, 0, count);
        Marshal.FreeHGlobal(pStatus);

        return statuses;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "[GetChannelStatuses] Exception");
        return null;
    }
}

private bool GetChannelName(int userId, int channelIndex, out string name)
{
    name = "";
    try
    {
        // Config Type 0x0301 = DD_CONFIG_ITEM_CHNN_CONFIG
        int size = Marshal.SizeOf(typeof(DD_CHANNEL_CONFIG));
        IntPtr pBuf = Marshal.AllocHGlobal(size);
        int returned = 0;

        // 0x0301 is DD_CHANNEL_CONFIG
        bool ok = DevSdkHelper.NET_SDK_GetDVRConfig(userId, 0x0301, channelIndex, pBuf, size, ref returned, false);
        if (ok)
        {
            var cfg = Marshal.PtrToStructure<DD_CHANNEL_CONFIG>(pBuf);
            name = Encoding.Default.GetString(cfg.name).TrimEnd('\0');
            Marshal.FreeHGlobal(pBuf);
            return !string.IsNullOrWhiteSpace(name);
        }
        Marshal.FreeHGlobal(pBuf);
    }
    catch { }
    return false;
}

private string? GetRtspUrl(int userId, int channelIndex)
{
    try
    {
        int bufLen = 1024;
        IntPtr p = Marshal.AllocHGlobal(bufLen);
        // 0 = Main Stream
        bool ok = DevSdkHelper.NET_SDK_GetRtspUrl(userId, channelIndex, 0, p);
        if (!ok)
        {
            Marshal.FreeHGlobal(p);
            return null;
        }

        string url = Marshal.PtrToStringAnsi(p);
        Marshal.FreeHGlobal(p);

        if (string.IsNullOrWhiteSpace(url)) return "";
        return url;
    }
    catch
    {
        return null;
    }
}

private TvtBridge.Models.StorageInfo GetStorage(long userId)
{
    var storage = new TvtBridge.Models.StorageInfo { Disks = new List<TvtBridge.Models.DiskInfo>() };

    // 1. Find Disk Handle
    var diskHandle = DevSdkHelper.NET_SDK_FindDisk((Int32)userId);
    _logger.LogDebug($"[GetStorage] FindDisk Handle: {diskHandle}");

    if (diskHandle <= 0)
    {
        _logger.LogWarning($"[GetStorage] FindDisk Failed! Err: {DevSdkHelper.NET_SDK_GetLastError()}");
        return storage;
    }

    try
    {
        var diskInfo = new NET_SDK_DISK_INFO();
        int foundCount = 0;
        // 2. Loop until no more disks
        for (int i = 0; i < 32; i++)
        {
            IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(diskInfo));
            try
            {
                Marshal.StructureToPtr(diskInfo, ptr, false);
                bool res = DevSdkHelper.NET_SDK_GetNextDiskInfo(diskHandle, ptr);
                if (!res) break;

                diskInfo = Marshal.PtrToStructure<NET_SDK_DISK_INFO>(ptr);
                foundCount++;

                _logger.LogDebug($"[GetStorage] Disk {i}: Index={diskInfo.diskIndex}, Status={diskInfo.diskStatus}, Total={diskInfo.diskTotalSpace}MB");

                long totalBytes = (long)diskInfo.diskTotalSpace * 1024 * 1024;
                long freeBytes = (long)diskInfo.diskFreeSpace * 1024 * 1024;

                storage.Disks.Add(new TvtBridge.Models.DiskInfo
                {
                    Name = $"Disk {diskInfo.diskIndex + 1}",
                    Type = "HDD",
                    TotalBytes = totalBytes,
                    FreeBytes = freeBytes,
                    UsedBytes = totalBytes - freeBytes,
                    Status = (diskInfo.diskStatus == 0) ? "Normal" : "Error"
                });
            }
            finally
            {
                Marshal.FreeHGlobal(ptr);
            }
        }
        
        storage.CalculateTotals();
        _logger.LogInformation($"[GetStorage] Found {storage.TotalDisks} disks. Total: {storage.TotalCapacityBytes / (1024.0 * 1024 * 1024):F2} GB");
    }
    catch (Exception ex)
    {
        _logger.LogError($"[GetStorage] Error: {ex.Message}");
    }
    finally
    {
        DevSdkHelper.NET_SDK_FindDiskClose(diskHandle);
    }

    return storage;
}
    }
}