using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TvtBridge.Models;
using TvtBridge.Config;
using DevSdkByCS;

namespace TvtBridge.Services
{
    public interface ISdkSessionManager
    {
        Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginAsync(SavedDevice device, bool forceFresh = false);
        Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginBySerialAsync(string serialNumber, string username, string password);
        Task LogoutAsync(string deviceId);
        int GetSessionHandle(string deviceId);
        Task<int> EnsureSessionAsync(string deviceId, bool forceFresh = false);
    }

    public class SdkSessionManager : ISdkSessionManager
    {
        private readonly ILogger<SdkSessionManager> _logger;
        private readonly TvtSdkManager _sdkManager;
        private readonly IDeviceManager _deviceManager;
        private readonly ConcurrentDictionary<string, (int Handle, DateTime LastUsed, string ConnectionType)> _activeSessions = new();
        
        // ⚡ PERFORMANCE: Per-device locks instead of one global lock.
        // Previously a global SemaphoreSlim(1,1) serialized ALL logins — so 4 concurrent P2P
        // streams could take 4×15s = 60s. Now each device has its own lock so different
        // devices login in parallel. The same device still gets only one concurrent login.
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _deviceLocks = new();
        private SemaphoreSlim GetDeviceLock(string deviceId) =>
            _deviceLocks.GetOrAdd(deviceId, _ => new SemaphoreSlim(1, 1));

        // 🛡️ SDK THREAD SAFETY & PERFORMANCE:
        // Static configurations like NET_SDK_SetNat2Addr get interleaved and corrupted if changed concurrently.
        // We serialize check-and-set updates to the NAT server globally, but allow blocking logins to run concurrently.
        private static string _currentNatServer = "";
        private static ushort _currentNatPort = 0;
        private static readonly SemaphoreSlim _natAddrLock = new(1, 1);

        private async Task EnsureNatAddressAsync(string server, ushort port)
        {
            await _natAddrLock.WaitAsync();
            try
            {
                if (_currentNatServer != server || _currentNatPort != port)
                {
                    _logger.LogInformation($"[P2P-LOGIN] Setting global NAT address to {server}:{port}");
                    DevSdkHelper.NET_SDK_SetNat2Addr(server, port);
                    _currentNatServer = server;
                    _currentNatPort = port;
                    await Task.Delay(100); // Small delay to let native SDK apply the settings
                }
            }
            finally
            {
                _natAddrLock.Release();
            }
        }

        public SdkSessionManager(ILogger<SdkSessionManager> logger, TvtSdkManager sdkManager, IDeviceManager deviceManager)
        {
            _logger = logger;
            _sdkManager = sdkManager;
            _deviceManager = deviceManager;
        }

        public int GetSessionHandle(string deviceId)
        {
            if (_activeSessions.TryGetValue(deviceId, out var session))
            {
                return session.Handle;
            }
            return -1;
        }

        public async Task<int> EnsureSessionAsync(string deviceId, bool forceFresh = false)
        {
            var device = _deviceManager.GetById(deviceId);
            if (device == null)
            {
                _logger.LogError($"[SESSION] ❌ EnsureSessionAsync: Device {deviceId} not found in device manager.");
                return -1;
            }

            _logger.LogInformation($"[SESSION-DIAG] EnsureSessionAsync: Device={device.Name} Id={device.Id} ConnectionMode={device.ConnectionMode} CloudId={device.CloudId} IP={device.IpAddress}");

            // Use LoginAsync with forceFresh to benefit from the built-in health check and reuse logic
            var result = await LoginAsync(device, forceFresh);
            return result.Success ? result.Handle : -1;
        }

        public async Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginAsync(SavedDevice device, bool forceFresh = false)
        {
            await _sdkManager.EnsureInitializedAsync();

            // ⚡ HOT PATH: Check cache WITHOUT acquiring any lock first.
            // If session is valid and cached, return immediately (zero contention).
            if (!forceFresh && _activeSessions.TryGetValue(device.Id, out var session))
            {
                _logger.LogInformation($"[SESSION] ✅ Reusing existing cached session for {device.Name} (Handle={session.Handle})");
                return (true, session.Handle, "Success (Cached)", null);
            }

            // ⚡ PER-DEVICE LOCK: Only one concurrent login per device; different devices proceed in parallel.
            var deviceLock = GetDeviceLock(device.Id);
            await deviceLock.WaitAsync();
            try
            {
                // DOUBLE-CHECK under the per-device lock
                if (!forceFresh && _activeSessions.TryGetValue(device.Id, out var activeSession))
                {
                    _logger.LogInformation($"[LOGIN-LOCK] Thread acquired lock but session is already active for {device.Name} (Handle={activeSession.Handle})");
                    return (true, activeSession.Handle, "Success (Cached)", null);
                }

                _logger.LogInformation($"[LOGIN] Starting {device.ConnectionMode.ToUpper()} login for {device.Name} (SN={device.CloudId})");

                NET_SDK_DEVICEINFO deviceInfo = new NET_SDK_DEVICEINFO();
                int handle = -1;
                string loginMode = "";

                if (device.ConnectionMode.ToLower() == "p2p")
                {
                    _logger.LogInformation($"[SESSION-DIAG] → Taking P2P branch for {device.Name}");
                    if (string.IsNullOrEmpty(device.CloudId))
                    {
                        return (false, -1, "SERIAL_NOT_FOUND: Device marked as P2P but CloudId is empty", null);
                    }

                    var p2pResult = await LoginBySerialInternalAsync(device.CloudId, device.Username, device.Password);
                    if (p2pResult.Success)
                    {
                        handle = p2pResult.Handle;
                        deviceInfo = p2pResult.DeviceInfo ?? new NET_SDK_DEVICEINFO();
                        loginMode = p2pResult.Message; // Contains NAT type
                    }
                    else
                    {
                        return p2pResult;
                    }
                }
                else // Default to LAN
                {
                    _logger.LogInformation($"[SESSION-DIAG] → Taking LAN/fallback branch for {device.Name} (ConnectionMode={device.ConnectionMode})");
                    bool skipLan = IsCloudDeployment() && IsPrivateIp(device.IpAddress);
                    if (skipLan)
                    {
                        _logger.LogInformation($"[LOGIN] Cloud deployment detected and IP '{device.IpAddress}' is private. Skipping LAN login attempt to avoid timeout.");
                        handle = -1;
                    }
                    else
                    {
                        handle = TryLanLogin(device, ref deviceInfo);
                    }
                    if (handle > 0) 
                    {
                        loginMode = "LAN (TCP)";
                    }
                    else
                    {
                        // Smart fallback 1: P2P via CloudId/serial number
                        if (!string.IsNullOrEmpty(device.CloudId))
                        {
                            _logger.LogWarning($"[LOGIN] ⚠️ LAN unreachable for {device.Name}. Falling back to P2P via CloudId={device.CloudId}");
                            var p2pFallback = await LoginBySerialInternalAsync(device.CloudId, device.Username, device.Password);
                            if (p2pFallback.Success)
                            {
                                handle = p2pFallback.Handle;
                                deviceInfo = p2pFallback.DeviceInfo ?? new NET_SDK_DEVICEINFO();
                                loginMode = p2pFallback.Message + " [LAN→P2P Fallback]";
                            }
                            else
                            {
                                _logger.LogError($"[LOGIN] ❌ LAN + P2P Fallback FAILED: {device.Name}. P2P Error: {p2pFallback.Message}");
                                return (false, -1, $"LAN and P2P fallback both failed: {p2pFallback.Message}", null);
                            }
                        }
                        // Smart fallback 2: Direct WAN login via RemoteIpAddress (port-forwarded public IP)
                        else if (!string.IsNullOrEmpty(device.RemoteIpAddress))
                        {
                            _logger.LogWarning($"[LOGIN] ⚠️ LAN unreachable for {device.Name} and no CloudId. Trying direct WAN IP: {device.RemoteIpAddress}");
                            handle = TryDirectWanLogin(device, ref deviceInfo);
                            if (handle > 0)
                            {
                                loginMode = "WAN (Direct IP)";
                            }
                            else
                            {
                                uint lastError = DevSdkHelper.NET_SDK_GetLastError();
                                string errorMsg = MapSdkError(lastError);
                                _logger.LogError($"[LOGIN] ❌ WAN Direct FAILED: {device.Name}. Error: {errorMsg}");
                                return (false, -1, $"NO_REACHABLE_PATH: LAN blocked (private IP in cloud) and WAN direct failed: {errorMsg}", null);
                            }
                        }
                        else
                        {
                            uint lastError = DevSdkHelper.NET_SDK_GetLastError();
                            string errorMsg = MapSdkError(lastError);
                            _logger.LogError($"[LOGIN] ❌ LAN FAILED: {device.Name}. Error Code: {lastError} ({errorMsg})");
                            // If cloud+private IP with no fallback path, emit a specific key so callers can stop retrying permanently
                            bool isPermanentlyUnreachable = IsCloudDeployment() && IsPrivateIp(device.IpAddress);
                            string errorKey = isPermanentlyUnreachable ? "NO_REACHABLE_PATH" : "LAN_FAILED";
                            return (false, -1, $"{errorKey}: LAN Login failed: {errorMsg}", null);
                        }
                    }
                }

                if (handle > 0)
                {
                    // Success common path
                    _logger.LogInformation($"[LOGIN] ✅ SUCCESS: {device.Name} logged in via {loginMode}. Handle={handle}");
                    _activeSessions[device.Id] = (handle, DateTime.UtcNow, loginMode);
                    
                    device.LastLoginMode = loginMode;
                    device.NatStatus = loginMode.Contains("NAT") ? "Connected" : "Local";
                    _deviceManager.Update(device.Id, device);
                    
                    return (true, handle, "Success", deviceInfo);
                }

                return (false, -1, "Unknown login failure", null);
            }
            finally
            {
                deviceLock.Release();
            }
        }

        public async Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginBySerialAsync(string serialNumber, string username, string password)
        {
            // LoginBySerial is called directly (not device-keyed), so we use a shared key
            var tempLock = _deviceLocks.GetOrAdd($"serial_{serialNumber}", _ => new SemaphoreSlim(1, 1));
            await tempLock.WaitAsync();
            try
            {
                return await LoginBySerialInternalAsync(serialNumber, username, password);
            }
            finally
            {
                tempLock.Release();
            }
        }

        private class LoginWrapper
        {
            public string Server;
            public ushort Port;
            public string Username;
            public string Password;
            public NET_SDK_CONNECT_TYPE ConnectType;
            public string SerialNumber;
            public NET_SDK_DEVICEINFO DeviceInfo;
            public int Handle;

            public void Run()
            {
                Handle = DevSdkHelper.NET_SDK_LoginEx(Server, Port, Username, Password, ref DeviceInfo, ConnectType, SerialNumber);
            }
        }

        private async Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginBySerialInternalAsync(string serialNumber, string username, string password)
        {
            await _sdkManager.EnsureInitializedAsync();
            
            serialNumber = serialNumber.Trim().ToUpper();
            NET_SDK_DEVICEINFO deviceInfo = new NET_SDK_DEVICEINFO();
            
            _logger.LogInformation($"[P2P-LOGIN] Initializing NAT Handshake for SN: {serialNumber}");

            int handle = -1;
            string mode = "WAN (NAT 2.0)";

            // NAT 2.0 server (passed directly to LoginEx; no global SetNat2Addr needed)
            string nat2Server = "d2020.autonat.com";
            ushort nat2Port = 7968;

            // Attempt NAT 2.0 — server address is passed directly to NET_SDK_LoginEx
            _logger.LogInformation($"[P2P-LOGIN] Step 1: Calling SDK LoginEx(NAT 2.0) for SN: {serialNumber} via {nat2Server}:{nat2Port}");
            
            var wrapper2 = new LoginWrapper
            {
                Server = nat2Server, // Pass server IP/host directly to LoginEx for thread-safe session initialization
                Port = nat2Port,
                Username = username,
                Password = password,
                ConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20,
                SerialNumber = serialNumber,
                DeviceInfo = new NET_SDK_DEVICEINFO()
            };

            try
            {
                var loginTask = Task.Run(() => wrapper2.Run());
                if (await Task.WhenAny(loginTask, Task.Delay(15000)) == loginTask)
                {
                    await loginTask;
                    handle = wrapper2.Handle;
                    deviceInfo = wrapper2.DeviceInfo;
                }
                else
                {
                    _logger.LogWarning($"[P2P-LOGIN] Native LoginEx (NAT 2.0) hung. Abandoning call.");
                    handle = -1;
                }
            }
            catch (Exception nativeEx)
            {
                _logger.LogError($"[P2P-LOGIN] Native exception in NET_SDK_LoginEx (NAT 2.0) for {serialNumber}: {nativeEx.GetType().Name} - {nativeEx.Message}");
                handle = -1;
            }

            if (handle <= 0)
            {
                uint err20 = DevSdkHelper.NET_SDK_GetLastError();
                _logger.LogWarning($"[P2P-LOGIN] NAT 2.0 failed (Error: {err20}). Trying NAT 1.0 fallback...");

                // Attempt NAT 1.0 (d2.autonat.com) — server address passed directly to LoginEx
                string nat1Server = "d2.autonat.com";
                ushort nat1Port = 20002;
                
                _logger.LogInformation($"[P2P-LOGIN] Step 2: Calling SDK LoginEx(NAT 1.0) for SN: {serialNumber} via {nat1Server}:{nat1Port}");

                var wrapper1 = new LoginWrapper
                {
                    Server = nat1Server, // Pass server IP/host directly to LoginEx
                    Port = nat1Port,
                    Username = username,
                    Password = password,
                    ConnectType = NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT,
                    SerialNumber = serialNumber,
                    DeviceInfo = new NET_SDK_DEVICEINFO()
                };

                try
                {
                    var loginTask = Task.Run(() => wrapper1.Run());
                    if (await Task.WhenAny(loginTask, Task.Delay(15000)) == loginTask)
                    {
                        await loginTask;
                        handle = wrapper1.Handle;
                        deviceInfo = wrapper1.DeviceInfo;
                    }
                    else
                    {
                        _logger.LogWarning($"[P2P-LOGIN] Native LoginEx (NAT 1.0) hung. Abandoning call.");
                        handle = -1;
                    }
                }
                catch (Exception nativeEx)
                {
                    _logger.LogError($"[P2P-LOGIN] Native exception in NET_SDK_LoginEx (NAT 1.0) for {serialNumber}: {nativeEx.GetType().Name} - {nativeEx.Message}");
                    handle = -1;
                }
                mode = "WAN (NAT 1.0)";
            }

            if (handle > 0)
            {
                // Mandatory Handshake Stabilization (Rule 8)
                _logger.LogInformation($"[P2P-LOGIN] 🛡️ Stabilizing P2P Session (Handle={handle})...");
                bool sessionReady = false;
                for (int i = 0; i < 3; i++)
                {
                    if (DevSdkHelper.NET_SDK_GetDeviceInfo(handle, ref deviceInfo))
                    {
                        sessionReady = true;
                        break;
                    }
                    _logger.LogWarning($"[P2P-LOGIN] Handshake pending for {serialNumber} (Attempt {i+1}/3)...");
                    await Task.Delay(500);
                }

                if (!sessionReady)
                {
                    _logger.LogWarning($"[P2P-LOGIN] ⚠️ Handshake incomplete for {serialNumber}. Metadata might be delayed.");
                }

                return (true, handle, mode, deviceInfo);
            }
            else
            {
                uint lastError = DevSdkHelper.NET_SDK_GetLastError();
                string errorKey = MapToStatusKey(lastError);
                string detailedError = MapSdkError(lastError);
                _logger.LogError($"[P2P-LOGIN] ❌ FAILED for {serialNumber}. SDK Error: {lastError} ({detailedError})");
                
                return (false, -1, $"{errorKey}: {detailedError}", null);
            }
        }

        private string MapToStatusKey(uint error)
        {
            return error switch
            {
                1 => "WRONG_PASSWORD",
                3 or 8 => "DEVICE_OFFLINE",
                25 => "SERIAL_NOT_FOUND",
                _ => "SDK_ERROR_CODE"
            };
        }

        private int TryLanLogin(SavedDevice device, ref NET_SDK_DEVICEINFO info)
        {
            if (string.IsNullOrEmpty(device.IpAddress) || device.IpAddress == "p2p.tvt.com") return -1;
            
            // Fast pre-check: Test TCP reachability before calling the blocking SDK login.
            // This prevents 30+ second SDK hangs and potential native crashes on unreachable hosts.
            try
            {
                using var tcpClient = new System.Net.Sockets.TcpClient();
                var connectTask = tcpClient.ConnectAsync(device.IpAddress, device.Port);
                if (!connectTask.Wait(TimeSpan.FromSeconds(2)))
                {
                    _logger.LogWarning($"[LAN-LOGIN] Pre-check: {device.IpAddress}:{device.Port} is NOT reachable (timeout). Skipping SDK login.");
                    return -1;
                }
            }
            catch
            {
                _logger.LogWarning($"[LAN-LOGIN] Pre-check: {device.IpAddress}:{device.Port} is NOT reachable (refused). Skipping SDK login.");
                return -1;
            }
            
            _logger.LogInformation($"[LAN-LOGIN] Attempting local connection: {device.IpAddress}:{device.Port}");
            return DevSdkHelper.NET_SDK_Login(device.IpAddress, (ushort)device.Port, device.Username, device.Password, ref info);
        }


        private int TryDirectWanLogin(SavedDevice device, ref NET_SDK_DEVICEINFO info)
        {
            if (string.IsNullOrEmpty(device.RemoteIpAddress)) return -1;
            _logger.LogInformation($"[WAN-DIRECT] Attempting port-forward connection: {device.RemoteIpAddress}:{device.Port}");
            return DevSdkHelper.NET_SDK_Login(device.RemoteIpAddress!, (ushort)device.Port, device.Username!, device.Password!, ref info);
        }

        public async Task LogoutAsync(string deviceId)
        {
            if (_activeSessions.TryRemove(deviceId, out var session))
            {
                _logger.LogInformation($"[SESSION] Logging out device {deviceId} (Handle={session.Handle})");
                await Task.Run(() => DevSdkHelper.NET_SDK_Logout(session.Handle));
            }
        }

        private string MapSdkError(uint error)
        {
            return error switch
            {
                1 => "Incorrect password",
                2 => "User not found",
                3 => "Timeout: Device is likely offline or network is too slow",
                4 => "Device connection limit reached",
                5 => "Device is being maintained",
                7 => "Login failed (Internal SDK error)",
                8 => "Network connection failed: NAT/P2P server unreachable or device is offline",
                12 => "Protocol version mismatch",
                20 => "User locked due to too many failed attempts",
                25 => "Serial number not found on P2P server. Please double check the ID.",
                _ => $"SDK Error {error}"
            };
        }

        private bool IsCloudDeployment()
        {
            return Environment.GetEnvironmentVariable("AWS_EXECUTION_ENV") != null || 
                   Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI") != null ||
                   Environment.GetEnvironmentVariable("ECS_CONTAINER_METADATA_URI_V4") != null;
        }

        private bool IsPrivateIp(string ip)
        {
            if (string.IsNullOrEmpty(ip)) return false;
            if (ip.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return true;
            if (System.Net.IPAddress.TryParse(ip, out var address))
            {
                byte[] bytes = address.GetAddressBytes();
                if (bytes.Length == 4) // IPv4
                {
                    if (bytes[0] == 10) return true;
                    if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
                    if (bytes[0] == 192 && bytes[1] == 168) return true;
                    if (bytes[0] == 127) return true;
                }
            }
            return false;
        }
    }
}
