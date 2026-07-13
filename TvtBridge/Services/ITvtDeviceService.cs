// =============================================================================
// ⚠️  STABLE BRIDGE SERVICE — DO NOT MODIFY WITHOUT RUNNING FULL CHANNEL SYNC TESTS
//    Channel discovery (SDK-Direct Probe), Status background worker (15s cycle)
//    NVR hardware port mapping: ChannelId == ChannelIndex (0-based hardware port)
//    Snapshot: VmsDesktopSolution\_StreamingCore\stable\ITvtDeviceService.cs
//    Last verified: Working — unique channel indices per NVR camera, no mirroring
// =============================================================================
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
using Microsoft.AspNetCore.SignalR;
using TvtBridge.Hubs;
using TvtBridge.Helpers;
using TvtBridge.Models;
using DevSdkByCS;

namespace TvtBridge.Services
{
    public record SessionInfo(long Handle, string IpAddress, int Port, string Username, string Password, DateTime CreatedAt, int ChannelCount, string DeviceType, string CloudId = "", string DeviceId = "", NET_SDK_CONNECT_TYPE ConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP, List<int>? WhitelistedIndices = null);


    public interface ITvtDeviceService
    {
        Task<(bool Success, string SessionId, string Message, int ChannelCount)> LoginAsync(string ipAddress, int port, string username, string password, int timeout = 5000, bool forceFresh = false, string cloudId = "", string deviceId = "");
        Task<(bool Success, string Message)> LogoutAsync(string sessionId);
        Task<DeviceInfo?> GetDeviceInfoAsync(string sessionId);
        Task<List<LanDeviceInfo>> DiscoverDevicesAsync(int timeoutSeconds, List<SavedDevice>? savedDevices = null);
        Task<bool> SyncDeviceNameAndChannelsAsync(string deviceId);
        SessionInfo? GetSessionInfo(string sessionId);
        TvtBridge.Models.StorageInfo? GetStorageInfo(string sessionId);
        List<ChannelInfo> GetChannelList(string sessionId);
        Task<(bool Success, string SessionId, SessionInfo? Session)> GetOrCreateSessionAsync(string deviceId);
        List<ChannelInfo> GetChannelListByHandle(int handle, int channelCount, string deviceType);
    }

    public class TvtDeviceService : ITvtDeviceService
    {
        private readonly ILogger<TvtDeviceService> _logger;
        private readonly ConcurrentDictionary<string, SessionInfo> _sessions = new();
        private readonly TvtBridge.Config.TvtSdkManager _sdkManager;
        private readonly ITvtAlarmService _alarmService;
        private readonly IDeviceManager _deviceManager; 
        private readonly IHubContext<EventHub> _hubContext;

        // Connection Pooling: Reuse sessions for same device credentials
        private readonly ConcurrentDictionary<string, (SessionInfo Session, DateTime LastUsed, int UseCount)> _sessionPool = new();
        private readonly TimeSpan _sessionTimeout = TimeSpan.FromMinutes(30); // Keep sessions alive for 30 minutes

        // Performance Optimization: Coalesce concurrent logins and cache device info
        private readonly ConcurrentDictionary<string, DateTime> _lastNvrSync = new();
        private readonly ConcurrentDictionary<string, Task<(bool Success, string SessionId, string Message, int ChannelCount)>> _loginTasks = new();
        private readonly ConcurrentDictionary<string, (DeviceInfo Info, DateTime Timestamp)> _deviceInfoCache = new();
        private static readonly SemaphoreSlim _nativeLoginLock = new SemaphoreSlim(5, 5); // Allow more concurrent logins

        public SessionInfo? GetSessionInfo(string sessionId) => _sessions.TryGetValue(sessionId, out var s) ? s : null;

        public async Task<(bool Success, string SessionId, SessionInfo? Session)> GetOrCreateSessionAsync(string deviceId)
        {
            // 1. Check existing sessions for this device
            var existing = _sessions.FirstOrDefault(s => s.Value.IpAddress == deviceId || s.Key == deviceId);
            if (!string.IsNullOrEmpty(existing.Key))
                return (true, existing.Key, existing.Value);

            // 2. Lookup device in manager
            var dev = _deviceManager.GetById(deviceId) ?? _deviceManager.GetAll().FirstOrDefault(d => d.IpAddress == deviceId);
            if (dev == null) return (false, "", null);

            // 3. Login
            var login = await LoginAsync(dev.IpAddress, dev.Port, dev.Username, dev.Password, cloudId: dev.CloudId ?? "", deviceId: dev.Id);
            if (login.Success)
            {
                var session = GetSessionInfo(login.SessionId);
                return (true, login.SessionId, session);
            }

            return (false, "", null);
        }

        public TvtBridge.Models.StorageInfo? GetStorageInfo(string sessionId)
        {
            if (!_sessions.TryGetValue(sessionId, out var session)) return null;

            // Try to return from DeviceInfo cache if recent
            string connectionKey = $"{session.IpAddress}:{session.Port}:{session.Username}:{session.CloudId}";
            if (_deviceInfoCache.TryGetValue(connectionKey, out var cache) && cache.Info.Storage != null)
            {
                return cache.Info.Storage;
            }

            return GetStorage(session.Handle);
        }

        public List<ChannelInfo> GetChannelList(string sessionId)
        {
            if (!_sessions.TryGetValue(sessionId, out var session)) return new List<ChannelInfo>();

            // Try to return from DeviceInfo cache
            string connectionKey = $"{session.IpAddress}:{session.Port}:{session.Username}:{session.CloudId}";
            if (_deviceInfoCache.TryGetValue(connectionKey, out var cache) && cache.Info.Channels != null && cache.Info.Channels.Count > 0)
            {
                return cache.Info.Channels;
            }

            return ProbeChannels(session);
        }

        private readonly ISdkSessionManager _sdkSessionManager;
        private readonly IServiceProvider _serviceProvider;

        public TvtDeviceService(ILogger<TvtDeviceService> logger, TvtBridge.Config.TvtSdkManager sdkManager, ITvtAlarmService alarmService, IDeviceManager deviceManager, ISdkSessionManager sdkSessionManager, IHubContext<EventHub> hubContext, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _sdkManager = sdkManager;
            _alarmService = alarmService;
            _deviceManager = deviceManager;
            _sdkSessionManager = sdkSessionManager;
            _hubContext = hubContext;
            _serviceProvider = serviceProvider;

            // Start background tasks
            Task.Run(async () =>
            {
                await Task.Delay(3000);
                while (true)
                {
                    try
                    {
                        await CheckAllDevicesStatusAsync();
                        CleanupExpiredSessions();
                        await Task.Delay(TimeSpan.FromSeconds(20));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "[Background] Error in TvtDeviceService worker");
                        await Task.Delay(TimeSpan.FromSeconds(5));
                    }
                }
            });
        }

        public async Task<(bool Success, string SessionId, string Message, int ChannelCount)> LoginAsync(
            string ipAddress, int port, string username, string password, int timeout = 5000, bool forceFresh = false, string cloudId = "", string deviceId = "")
        {
            // Resolve device to get ConnectionMode
            var device = !string.IsNullOrEmpty(deviceId) ? _deviceManager.GetById(deviceId) : null;
            if (device == null)
            {
                // Fallback for ad-hoc logins (discovery)
                device = new SavedDevice { 
                    IpAddress = ipAddress, 
                    Port = port, 
                    Username = username, 
                    Password = password, 
                    CloudId = cloudId,
                    ConnectionMode = (!string.IsNullOrEmpty(cloudId) && (string.IsNullOrEmpty(ipAddress) || ipAddress == "p2p.tvt.com")) ? "p2p" : "lan"
                };
            }

            var result = await _sdkSessionManager.LoginAsync(device, forceFresh);
            if (result.Success)
            {
                var sessionId = Guid.NewGuid().ToString();
                string devType = result.DeviceInfo?.deviceType == 1 ? "nvr" : "camera";
                int channels = result.DeviceInfo?.videoInputNum ?? 32;

                var session = new SessionInfo(result.Handle, device.IpAddress, device.Port, device.Username, device.Password, DateTime.UtcNow, channels, devType, device.CloudId ?? "", device.Id, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_TCP, device.WhitelistedChannelIndices);
                _sessions[sessionId] = session;
                
                // Start alarm listening
                _alarmService.StartListening(result.Handle, sessionId);

                return (true, sessionId, "Login successful", channels);
            }

            return (false, "", result.Message, 0);
        }

        public async Task<(bool Success, string Message)> LogoutAsync(string sessionId)
        {
            return await Task.Run(() =>
            {
                if (_sessions.TryRemove(sessionId, out var session))
                {
                    // Check if this session is pooled and still in use
                    string connectionKey = $"{session.IpAddress}:{session.Port}:{session.Username}:{session.CloudId}";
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
                            // Last use, remove from pool
                            _sessionPool.TryRemove(connectionKey, out _);
                        }
                    }

                    // Underlying SDK handles are managed globally and cached by ISdkSessionManager.
                    // Do NOT call NET_SDK_Logout here to prevent destroying shared handles used by live video streaming.
                    _logger.LogInformation($"[Logout] Local wrapper session {sessionId} closed (Underlying SDK handle preserved globally).");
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
                    _logger.LogInformation($"Cleaning up expired pooled session wrapper for {key}");
                }
            }
        }

        private async Task<bool> TestSessionAlive(long handle)
        {
            try
            {
                // Try a lightweight SDK call to test if session is alive
                // Using GetDeviceInfo as it's relatively lightweight
                await _nativeLoginLock.WaitAsync();
                try
                {
                    var deviceInfo = new NET_SDK_DEVICEINFO();
                    bool result = DevSdkHelper.NET_SDK_GetDeviceInfo((int)handle, ref deviceInfo);
                    return result;
                }
                finally { _nativeLoginLock.Release(); }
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

            // Prevent background sync collision (Error 9) if the device is actively streaming
            var liveStreamService = _serviceProvider.GetService(typeof(ITvtLiveStreamService)) as ITvtLiveStreamService;
            if (liveStreamService != null && liveStreamService.HasActiveStreams(deviceId))
            {
                _logger.LogInformation($"[Sync] Skipping sync for device {device.Name} ({deviceId}) because it has active live streams.");
                return false;
            }

            _logger.LogInformation($"[Sync] Starting sync for device {device.Name} ({device.IpAddress})");

            var loginRes = await LoginAsync(
                device.IpAddress, 
                device.Port, 
                device.Username ?? "admin", 
                device.Password ?? "123456", 
                5000, 
                false, // Use existing session if available! Don't kill live streams.
                device.CloudId ?? "",
                device.Id // Pass ID so session knows its owner
            );
            
            if (!loginRes.Success)
            {
                _logger.LogWarning($"[Sync] Failed to login for sync: {loginRes.Message}");
                // Mark offline if login fails
                if (device.Status != "offline")
                {
                    _deviceManager.UpdateStatus(device.Id, "offline");
                }
                return false;
            }

            try
            {
                var session = GetSessionInfo(loginRes.SessionId);
                if (session == null) return false;

                // 1. Get Real Name and Serial Number
                bool hasInfo = false;
                string realName = "", serial = "", model = "", firmware = "";

                await _nativeLoginLock.WaitAsync();
                try
                {
                    var sdkInfo = new NET_SDK_DEVICEINFO();
                    if (DevSdkHelper.NET_SDK_GetDeviceInfo((int)session.Handle, ref sdkInfo))
                    {
                        hasInfo = true;
                        realName = Encoding.Default.GetString(sdkInfo.deviceName).TrimEnd('\0').Trim();
                        serial = Encoding.UTF8.GetString(sdkInfo.szSN).TrimEnd('\0').Trim();
                        model = Encoding.Default.GetString(sdkInfo.deviceProduct).TrimEnd('\0').Trim();
                        firmware = Encoding.Default.GetString(sdkInfo.firmwareVersion).TrimEnd('\0').Trim();
                    }
                }
                finally { _nativeLoginLock.Release(); }

                if (hasInfo)
                {
                    if (!string.IsNullOrWhiteSpace(realName) && realName != device.Name)
                    {
                        _logger.LogInformation($"[Sync] Name update: {device.Name} -> {realName}");
                        device.Name = realName;
                    }

                    // Extract Serial Number
                    if (!string.IsNullOrEmpty(serial) && serial != device.CloudId)
                    {
                        _logger.LogInformation($"[Sync] Serial update: Found {serial}");
                        device.CloudId = serial;
                    }

                    // Also update Model/Firmware if available
                    device.Model = model;
                    device.Firmware = firmware;
                }

                // 2. Get Channels (Direct probe to bypass cache and apply remote-force-online logic)
                var channels = ProbeChannels(session);
                if (channels != null && channels.Count > 0)
                {
                    _logger.LogInformation($"[Sync] Updating {channels.Count} channels for {device.Name}");
                    
                    // PIPELINE PROTECTION: If the existing database records already have custom configured channel names,
                    // but the newly probed list contains ONLY generic fallback names (Channel X, Camera X),
                    // DO NOT overwrite the custom names. Instead, preserve the custom names while updating online status.
                    bool existingHasCustomNames = device.ChannelsList != null && device.ChannelsList.Any(c => 
                        !string.IsNullOrWhiteSpace(c.Name) && 
                        !c.Name.StartsWith("Channel", StringComparison.OrdinalIgnoreCase) && 
                        !c.Name.StartsWith("Camera", StringComparison.OrdinalIgnoreCase) && 
                        !c.Name.StartsWith("CH", StringComparison.OrdinalIgnoreCase));

                    bool newHasCustomNames = channels.Any(c => 
                        !string.IsNullOrWhiteSpace(c.Name) && 
                        !c.Name.StartsWith("Channel", StringComparison.OrdinalIgnoreCase) && 
                        !c.Name.StartsWith("Camera", StringComparison.OrdinalIgnoreCase) && 
                        !c.Name.StartsWith("CH", StringComparison.OrdinalIgnoreCase));

                    if (existingHasCustomNames && !newHasCustomNames)
                    {
                        _logger.LogInformation($"[Sync] Preserving existing custom channel names for {device.Name} while updating connection status.");
                        
                        // Merge connection status into existing channels list
                        var existingMap = device.ChannelsList!.ToDictionary(c => c.ChannelIndex);
                        foreach (var newCh in channels)
                        {
                            if (existingMap.TryGetValue(newCh.ChannelIndex, out var extCh))
                            {
                                extCh.Online = newCh.Online;
                                extCh.IsOnline = newCh.IsOnline;
                                if (!string.IsNullOrEmpty(newCh.RtspUrl)) extCh.RtspUrl = newCh.RtspUrl;
                                extCh.IpAddress = newCh.IpAddress;
                                extCh.Port = newCh.Port;
                            }
                            else
                            {
                                device.ChannelsList!.Add(newCh);
                            }
                        }
                        device.Channels = device.ChannelsList!.Count;
                    }
                    else
                    {
                        device.ChannelsList = channels;
                        device.Channels = channels.Count;
                    }
                }

                // 3. Get Storage (PROACTIVE)
                var storage = GetStorageInfo(loginRes.SessionId);
                if (storage != null)
                {
                    _logger.LogInformation($"[Sync] Updating storage for {device.Name}: {storage.TotalCapacityBytes / (1024.0 * 1024 * 1024):F1} GB ({storage.Disks.Count} disks)");
                    device.Storage = storage;
                }
                else
                {
                    _logger.LogWarning($"[Sync] Could not retrieve storage info for {device.Name} during sync.");
                }

                device.UpdatedAt = DateTime.UtcNow;
                device.Status = "online";
                _deviceManager.Update(device.Id, device);

                // PROACTIVE CACHE UPDATE: Ensure streaming is instant after a manual sync
                string connectionKey = $"{device.IpAddress}:{device.Port}:{device.Username}:{device.CloudId}";
                var currentInfo = new DeviceInfo
                {
                    DeviceId = loginRes.SessionId,
                    DeviceName = device.Name,
                    SerialNumber = device.CloudId ?? "",
                    DeviceType = device.Type,
                    ChannelCount = device.Channels,
                    Channels = device.ChannelsList ?? new(),
                    Storage = device.Storage,
                    FirmwareVersion = device.Firmware ?? "1.0"
                };
                _deviceInfoCache[connectionKey] = (currentInfo, DateTime.UtcNow);
                _logger.LogInformation($"[SYNC-SAVE-SUCCESS] Device {device.Name} (Count: {device.Channels}) fully persisted to database and cache.");

                // BROADCAST FULL UPDATE TO SIGNALR CLIENTS
                await _hubContext.Clients.Group("status_updates").SendAsync("DeviceUpdated", device);
                await _hubContext.Clients.Group($"device_{device.Id}").SendAsync("DeviceUpdated", device);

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
            var session = GetSessionInfo(sessionId);
            if (session == null) return null;

            string connectionKey = $"{session.IpAddress}:{session.Port}:{session.Username}:{session.CloudId}";

            // 1. FAST PATH: Return cached info if available and not too old
            if (_deviceInfoCache.TryGetValue(connectionKey, out var cache) && (DateTime.UtcNow - cache.Timestamp).TotalSeconds < 300)
            {
                // If it has channels, we are good to go
                if (cache.Info.Channels != null && cache.Info.Channels.Count > 0)
                {
                    _logger.LogInformation($"[DeviceInfo] Returning cached info for {connectionKey}");
                    var info = cache.Info;
                    info.DeviceId = sessionId;
                    return info;
                }
            }

            // 2. SLOW PATH: Probe SDK
            return await Task.Run(async () =>
            {
                bool ret = false;
                string devName = "TVT Device";
                string serialNum = "";
                string firmware = "1.0.0";

                await _nativeLoginLock.WaitAsync();
                try
                {
                    var sdkInfo = new NET_SDK_DEVICEINFO();
                    ret = DevSdkHelper.NET_SDK_GetDeviceInfo((int)session.Handle, ref sdkInfo);
                    if (ret)
                    {
                        devName = Encoding.Default.GetString(sdkInfo.deviceName).TrimEnd('\0').Trim();
                        serialNum = Encoding.UTF8.GetString(sdkInfo.szSN).TrimEnd('\0').Trim();
                        firmware = Encoding.UTF8.GetString(sdkInfo.firmwareVersion).TrimEnd('\0').Trim();
                    }
                }
                finally { _nativeLoginLock.Release(); }

                // Discover Active Channels
                var channels = ProbeChannels(session);

                // Get Storage
                var storage = GetStorage(session.Handle);

                var info = new DeviceInfo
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

                // Update Cache
                _deviceInfoCache[connectionKey] = (info, DateTime.UtcNow);
                return info;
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

                _logger.LogInformation($"[Discover] Scanning {new IPAddress(network)}/{32 - hostBits} ({hostCount} hosts, ports {string.Join(",", cameraPorts)})");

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

                string type = (port == 9008 || port == 80) ? "camera" : "nvr";

                // Generate a better default name if devName is still empty
                if (string.IsNullOrWhiteSpace(devName))
                {
                    devName = (type == "camera") ? $"Camera @ {ip}" : $"NVR @ {ip}";
                }

                var info = new LanDeviceInfo
                {
                    IpAddress = ip,
                    MacAddress = mac,
                    Port = port,
                    HttpPort = httpPort,
                    SerialNumber = serial,
                    DeviceName = devName,
                    Version = string.Empty,
                    DeviceType = type,
                    ChannelCount = channels == 0 ? 1 : channels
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
                    DeviceName = string.IsNullOrWhiteSpace(devName) ? $"IPC @ {ip}" : devName,
                    Version = ver,
                    DeviceType = string.IsNullOrWhiteSpace(model) ? (pData.netport == 9008 ? "camera" : "nvr") : model,
                    ChannelCount = pData.nChannelCount == 0 ? 1 : pData.nChannelCount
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

        public List<ChannelInfo> GetChannelListByHandle(int handle, int channelCount, string deviceType)
        {
            var channels = new List<ChannelInfo>();
            for (int i = 0; i < channelCount; i++)
            {
                string name = $"Channel {i + 1}";
                
                // Get name from SDK
                if (GetChannelName(handle, i, out string cfgName))
                {
                    name = cfgName;
                }

                channels.Add(new ChannelInfo
                {
                    Id = $"new_{i}",
                    ChannelId = i,
                    ChannelIndex = i,
                    Name = name.Trim(),
                    ChannelName = name.Trim(),
                    IsOnline = true,
                    Online = true
                });
            }
            return channels;
        }

        private List<ChannelInfo> ProbeChannels(SessionInfo session)
        {
            var list = new List<ChannelInfo>();
            _logger.LogInformation($"[Probe] Thorough channel probe for {session.IpAddress} (Type: {session.DeviceType})");

            int userId = (int)session.Handle;
            int maxChannels = session.ChannelCount > 0 ? session.ChannelCount : 32;

            // STABILIZATION: For P2P/NAT sessions, wait a moment for the handshake to fully settle
            // before hammering the device with metadata requests (GetChannelStatuses, GetIpcList).
            if (!string.IsNullOrEmpty(session.CloudId))
            {
                Thread.Sleep(1500);
            }

            // 1. Get detailed IPC list (Best source for IP camera status and configured names on NVRs)
            var ipcs = GetIpcList(userId);
            var ipcMap = new Dictionary<int, NET_SDK_IPC_DEVICE_INFO>();
            if (ipcs != null)
            {
                foreach (var ipc in ipcs)
                {
                    ipcMap[ipc.channel] = ipc;
                }
                _logger.LogInformation($"[Probe] Found {ipcs.Count} IP channels in detailed IPC list.");
            }

            // 1. Get detailed channel statuses (accurate names and connection status)
            var statuses = GetChannelStatuses(userId, maxChannels);
            
            // RETRY LOGIC: If GetChannelStatuses failed (common for busy P2P devices), retry once after a short wait.
            if (statuses == null || statuses.Count == 0)
            {
                _logger.LogInformation($"[Probe] Status probe failed (Err 9?). Retrying after 1s...");
                Thread.Sleep(1000);
                statuses = GetChannelStatuses(userId, maxChannels);
            }
            
            if (statuses != null && statuses.Count > 0)
            {
                _logger.LogInformation($"[Probe] Received {statuses.Count} channel status records from device.");
                
                bool isRemote = !string.IsNullOrEmpty(session.CloudId);
                // REFINEMENT: Some NVRs report as 'camera' type in SDK but have multiple channels.
                // We treat any multi-channel device as an NVR for status forcing.
                bool isNvrType = session.DeviceType?.ToLower() == "nvr" || 
                                 session.DeviceType?.ToLower() == "n_dvr" || 
                                 session.ChannelCount > 1;

                foreach (var status in statuses)
                {
                    int i = status.channel;
                    bool isOnline = status.status == 1; // Actual SDK connection status
                    string? name = status.GetName();
                    
                    // Priority B: Get specific channel name from config/IPC map
                    if (string.IsNullOrEmpty(name) || name.StartsWith("Channel", StringComparison.OrdinalIgnoreCase) || name.StartsWith("CH", StringComparison.OrdinalIgnoreCase) || name.Contains("\0"))
                    {
                        if (ipcMap.TryGetValue(i, out var ipcInfo))
                        {
                            name = Encoding.Default.GetString(ipcInfo.szChlname).TrimEnd('\0').Trim();
                        }
                        
                        if (string.IsNullOrEmpty(name) && GetChannelName(userId, i, out string cfgName))
                        {
                            name = cfgName;
                        }
                    }

                    // NVR FILTER: Only include channels that are actually configured cameras.
                    // An active channel is one that:
                    // 1. Has a record in the IPC map (explicitly configured IP camera)
                    // 2. OR has a custom user-defined name (anything other than "Channel X")
                    // 3. OR is a standalone IPC/Camera device.
                    
                    bool isGenericName = name.StartsWith("Channel", StringComparison.OrdinalIgnoreCase) || 
                                         name.StartsWith("CH", StringComparison.OrdinalIgnoreCase) ||
                                         name.StartsWith("Camera", StringComparison.OrdinalIgnoreCase);

                    bool isConfiguredIpc = ipcMap.ContainsKey(i);

                    bool isWhitelisted = session.WhitelistedIndices != null && session.WhitelistedIndices.Contains(i);

                    if (isNvrType && isGenericName && !isConfiguredIpc && !isWhitelisted)
                    {
                        continue; // Hide empty/unconfigured slots unless they are explicitly whitelisted
                    }

                    // Source C: RTSP Verification
                    string? rtsp = GetRtspUrl(userId, i);

                    bool isStandaloneCamera = session.DeviceType?.ToLower() == "camera" || session.DeviceType?.ToLower() == "ipc";
                    if (string.IsNullOrEmpty(name)) name = $"Channel {i + 1}";
                    name = name.Replace("\0", "").Trim();

                    // Correct RTSP URL if it contains incomplete IP info
                    if (rtsp != null && (rtsp.Contains("://:") || rtsp.StartsWith("rtsp://:")))
                    {
                        rtsp = rtsp.Replace("rtsp://:", $"rtsp://{session.IpAddress}:");
                    }

                    var chInfo = new ChannelInfo
                    {
                        Id = $"{session.DeviceId}_{i}", 
                        DeviceId = session.DeviceId,
                        ChannelId = i,
                        ChannelIndex = i,
                        Name = name,
                        ChannelName = name,
                        Online = isOnline,
                        IsOnline = isOnline,
                        CameraType = isStandaloneCamera ? "IPC" : "NVR Channel",
                        RtspUrl = rtsp,
                        IpAddress = session.IpAddress,
                        Port = session.Port
                    };

                    list.Add(chInfo);
                    _logger.LogDebug($"[Probe] Identified Ch {i}: '{name}' (Online={isOnline})");
                }
            }
            if ((statuses == null || statuses.Count == 0) && (ipcMap != null && ipcMap.Count > 0))
            {
                _logger.LogInformation($"[Probe] Status probe failed, but found {ipcMap.Count} channels in IPC list. Using IPC list as primary source.");
                foreach (var kvp in ipcMap.OrderBy(x => x.Key))
                {
                    int i = kvp.Key;
                    var ipc = kvp.Value;
                    string name = Encoding.Default.GetString(ipc.szChlname).TrimEnd('\0').Trim();
                    if (string.IsNullOrEmpty(name)) name = $"Camera {i + 1}";

                    list.Add(new ChannelInfo
                    {
                        Id = $"{session.DeviceId}_{i}",
                        DeviceId = session.DeviceId,
                        ChannelId = i,
                        ChannelIndex = i,
                        Name = name,
                        ChannelName = name,
                        Online = true,
                        IsOnline = true,
                        CameraType = "NVR Channel",
                        IpAddress = session.IpAddress,
                        Port = session.Port
                    });
                }
            }
            else if (statuses == null || statuses.Count == 0)
            {
                _logger.LogWarning($"[Probe] Could not retrieve channel statuses or IPC list. Falling back to generic list for {maxChannels} channels.");
                // Fallback: If status probe fails totally, we only show a minimal set of channels 
                // to avoid the "default channel list" (32 empty slots) which users want to hide.
                int fallbackCount = Math.Min(maxChannels, 4); 
                for (int i = 0; i < fallbackCount; i++)
                {
                     list.Add(new ChannelInfo 
                     { 
                         Id = $"{session.DeviceId}_{i}",
                         DeviceId = session.DeviceId,
                         ChannelId = i, 
                         ChannelIndex = i, 
                         ChannelName = $"Channel {i+1}", 
                         Name = $"Channel {i+1}",
                         Online = true, 
                         IsOnline = true,
                         CameraType = (session.DeviceType?.ToLower() == "camera" || session.DeviceType?.ToLower() == "ipc") ? "IPC" : "NVR Channel",
                         IpAddress = session.IpAddress,
                         Port = session.Port
                     });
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

        private List<NET_SDK_CH_DEVICE_STATUS>? GetChannelStatuses(int userId, int maxChannels)
        {
            try
            {
                int structSize = NET_SDK_CH_DEVICE_STATUS.GetSize();
                int bufferSize = maxChannels * structSize;
                IntPtr pStatus = Marshal.AllocHGlobal(bufferSize);
                int outCount = 0;

                bool ret = DevSdkHelper.NET_SDK_GetDeviceCHStatus(userId, pStatus, bufferSize, ref outCount);
                if (!ret)
                {
                    Marshal.FreeHGlobal(pStatus);
                    return null;
                }

                var list = new List<NET_SDK_CH_DEVICE_STATUS>();
                for (int i = 0; i < outCount; i++)
                {
                    IntPtr currentPtr = IntPtr.Add(pStatus, i * structSize);
                    var status = Marshal.PtrToStructure<NET_SDK_CH_DEVICE_STATUS>(currentPtr);
                    list.Add(status);
                }

                Marshal.FreeHGlobal(pStatus);
                return list;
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

                string? url = Marshal.PtrToStringAnsi(p);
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
                uint lastErr = DevSdkHelper.NET_SDK_GetLastError();
                _logger.LogWarning($"[GetStorage] FindDisk Failed! Err: {lastErr}");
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
                        if (!res)
                        {
                            uint err = DevSdkHelper.NET_SDK_GetLastError();
                            _logger.LogWarning($"[GetStorage] GetNextDiskInfo returned false on disk {i}. LastError: {err}");
                            break;
                        }

                        diskInfo = Marshal.PtrToStructure<NET_SDK_DISK_INFO>(ptr);
                        foundCount++;

                        _logger.LogDebug($"[GetStorage] Disk {i}: Index={diskInfo.diskIndex}, Status={diskInfo.diskStatus}, Total={diskInfo.diskTotalSpace}MB");

                        long totalBytes = (long)diskInfo.diskTotalSpace * 1024 * 1024;
                        long freeBytes = (long)diskInfo.diskFreeSpace * 1024 * 1024;

                        // Sanity Check: Ensure total capacity is at least 5 GB to filter out garbage readings from diskless units
                        if (totalBytes > 5L * 1024 * 1024 * 1024)
                        {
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

        private DateTime _lastStatusCheck = DateTime.MinValue;
        private readonly ConcurrentDictionary<string, DateTime> _lastP2PCheck = new();

        public async Task CheckAllDevicesStatusAsync()
        {
            await _sdkManager.EnsureInitializedAsync();

            bool isFirstRun = (_lastStatusCheck == DateTime.MinValue);
            // Allow more frequent checks if it's not the first run, but still throttle
            if (!isFirstRun && (DateTime.UtcNow - _lastStatusCheck < TimeSpan.FromSeconds(30))) return;

            _lastStatusCheck = DateTime.UtcNow;
            _logger.LogInformation($"[StatusCheck] Starting proactive status check and metadata validation...");

            var devices = _deviceManager.GetAll(MongoUserManager.AdminUserId);
            
            foreach (var dev in devices)
            {
                try
                {
                    // Prevent background check/login collision (Error 9) if the device is actively streaming
                    var liveStreamService = _serviceProvider.GetService(typeof(ITvtLiveStreamService)) as ITvtLiveStreamService;
                    if (liveStreamService != null && liveStreamService.HasActiveStreams(dev.Id))
                    {
                        _logger.LogInformation($"[StatusCheck] Skipping proactive status check for {dev.Name} because it has active live streams.");
                        continue;
                    }

                    bool isP2P = dev.ConnectionMode?.ToLower() == "p2p" ||
                                 (string.IsNullOrEmpty(dev.IpAddress) && !string.IsNullOrEmpty(dev.CloudId));
                    
                    int handle = -1;
                    if (isP2P)
                    {
                        // 1. Check if we already have a valid session cached
                        handle = _sdkSessionManager.GetSessionHandle(dev.Id);
                        
                        // 2. If no active session, check if we should throttle the background login check
                        if (handle <= 0)
                        {
                            bool isCurrentlyOnline = dev.Status?.ToLower() == "online";
                            TimeSpan throttleInterval = isCurrentlyOnline ? TimeSpan.FromMinutes(2) : TimeSpan.FromMinutes(5);
                            
                            if (_lastP2PCheck.TryGetValue(dev.Id, out var lastCheckTime) && 
                                (DateTime.UtcNow - lastCheckTime < throttleInterval))
                            {
                                continue; // Skipped (throttled)
                            }
                            
                            _logger.LogInformation($"[StatusCheck] Actively checking P2P device {dev.Name} (SN={dev.CloudId})");
                            _lastP2PCheck[dev.Id] = DateTime.UtcNow;
                            handle = await _sdkSessionManager.EnsureSessionAsync(dev.Id);
                        }
                    }
                    else
                    {
                        handle = await _sdkSessionManager.EnsureSessionAsync(dev.Id);
                    }

                    bool isOnline = handle > 0;

                    bool statusChanged = isOnline != (dev.Status?.ToLower() == "online");
                    bool hasOnlineChannels = dev.ChannelsList != null && dev.ChannelsList.Any(c => c.Online || c.IsOnline);
                    bool needsSync = isOnline && (dev.ChannelsList == null || dev.ChannelsList.Count == 0 || dev.Storage == null || dev.Storage.TotalDisks == 0 || (DateTime.UtcNow - dev.UpdatedAt > TimeSpan.FromHours(12)));

                    if (statusChanged || needsSync || (!isOnline && hasOnlineChannels))
                    {
                        if (statusChanged || (!isOnline && hasOnlineChannels))
                        {
                            string newStatus = isOnline ? "online" : "offline";
                            dev.Status = newStatus;
                            
                            // Proactively mark channels offline locally to match DB propagation
                            if (!isOnline && dev.ChannelsList != null)
                            {
                                foreach (var ch in dev.ChannelsList)
                                {
                                    ch.Online = false;
                                    ch.IsOnline = false;
                                }
                            }
                            
                            _deviceManager.UpdateStatus(dev.Id, newStatus);
                            _logger.LogInformation($"[StatusCheck] {dev.Name} changed to {newStatus.ToUpper()}");

                            // BROADCAST TO SIGNALR CLIENTS
                            await _hubContext.Clients.Group("status_updates").SendAsync("DeviceStatusChange", new { DeviceId = dev.Id, Status = newStatus });
                            await _hubContext.Clients.Group($"device_{dev.Id}").SendAsync("DeviceStatusChange", new { DeviceId = dev.Id, Status = newStatus });
                        }

                        if (needsSync)
                        {
                            _logger.LogInformation($"[StatusCheck] {dev.Name} is online but missing metadata. Triggering background sync...");
                            _ = Task.Run(async () => {
                                try {
                                    await SyncDeviceNameAndChannelsAsync(dev.Id);
                                } catch (Exception ex) {
                                    _logger.LogError($"[StatusCheck] Async sync failed for {dev.Name}: {ex.Message}");
                                }
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"[StatusCheck] Error checking {dev.Name}: {ex.Message}");
                }
            }
        }
    }
}