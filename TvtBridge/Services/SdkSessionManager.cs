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
        Task<int> EnsureSessionAsync(string deviceId);
    }

    public class SdkSessionManager : ISdkSessionManager
    {
        private readonly ILogger<SdkSessionManager> _logger;
        private readonly TvtSdkManager _sdkManager;
        private readonly IDeviceManager _deviceManager;
        private readonly ConcurrentDictionary<string, (int Handle, DateTime LastUsed, string ConnectionType)> _activeSessions = new();
        private readonly SemaphoreSlim _loginLock = new(5, 5); // Allow concurrent logins but limited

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

        public async Task<int> EnsureSessionAsync(string deviceId)
        {
            var device = _deviceManager.GetById(deviceId);
            if (device == null) return -1;

            // Use LoginAsync with forceFresh=false to benefit from the built-in health check and reuse logic
            var result = await LoginAsync(device, false);
            return result.Success ? result.Handle : -1;
        }

        public async Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginAsync(SavedDevice device, bool forceFresh = false)
        {
            await _sdkManager.EnsureInitializedAsync();

            if (!forceFresh && _activeSessions.TryGetValue(device.Id, out var session))
            {
                // PROACTIVE CHECK: Verify if the cached handle is still alive
                var deviceInfoTest = new NET_SDK_DEVICEINFO();
                if (DevSdkHelper.NET_SDK_GetDeviceInfo(session.Handle, ref deviceInfoTest))
                {
                    _logger.LogInformation($"[SESSION] Reusing existing ALIVE session for {device.Name} (Handle={session.Handle})");
                    return (true, session.Handle, "Success (Cached)", null);
                }
                else
                {
                    _logger.LogWarning($"[SESSION] Cached handle {session.Handle} for {device.Name} is STALE. Removing and performing fresh login.");
                    _activeSessions.TryRemove(device.Id, out _);
                    // Continue to full login...
                }
            }

            await _loginLock.WaitAsync();
            try
            {
                _logger.LogInformation($"[LOGIN] Starting {device.ConnectionMode.ToUpper()} login for {device.Name} (SN={device.CloudId})");

                NET_SDK_DEVICEINFO deviceInfo = new NET_SDK_DEVICEINFO();
                int handle = -1;
                string loginMode = "";

                if (device.ConnectionMode.ToLower() == "p2p")
                {
                    if (string.IsNullOrEmpty(device.CloudId))
                    {
                        return (false, -1, "SERIAL_NOT_FOUND: Device marked as P2P but CloudId is empty", null);
                    }

                    var p2pResult = await LoginBySerialAsync(device.CloudId, device.Username, device.Password);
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
                    handle = TryLanLogin(device, ref deviceInfo);
                    if (handle > 0) 
                    {
                        loginMode = "LAN (TCP)";
                    }
                    else
                    {
                        // Legacy fallback for devices with SN but marked as LAN? 
                        // User requirement says: If connectionMode == "lan": use IP + port.
                        // So we strictly fail here if LAN fails.
                        uint lastError = DevSdkHelper.NET_SDK_GetLastError();
                        string errorMsg = MapSdkError(lastError);
                        _logger.LogError($"[LOGIN] ❌ LAN FAILED: {device.Name}. Error Code: {lastError} ({errorMsg})");
                        return (false, -1, $"LAN Login failed: {errorMsg}", null);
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
                _loginLock.Release();
            }
        }

        public async Task<(bool Success, int Handle, string Message, NET_SDK_DEVICEINFO? DeviceInfo)> LoginBySerialAsync(string serialNumber, string username, string password)
        {
            await _sdkManager.EnsureInitializedAsync();
            
            serialNumber = serialNumber.Trim().ToUpper();
            NET_SDK_DEVICEINFO deviceInfo = new NET_SDK_DEVICEINFO();
            
            _logger.LogInformation($"[P2P-LOGIN] Initializing NAT Handshake for SN: {serialNumber}");

            // Rule 6: Set NAT 2.0 server
            string nat2Server = "d2020.autonat.com";
            ushort nat2Port = 7968;
            _logger.LogInformation($"[P2P-LOGIN] Step 1: Setting NAT 2.0 Server: {nat2Server}:{nat2Port}");
            DevSdkHelper.NET_SDK_SetNat2Addr(nat2Server, nat2Port);

            // Attempt NAT 2.0
            _logger.LogInformation($"[P2P-LOGIN] Step 2: Calling SDK LoginEx(NAT 2.0) for SN: {serialNumber}");
            int handle = DevSdkHelper.NET_SDK_LoginEx(nat2Server, nat2Port, username, password, ref deviceInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT20, serialNumber);
            string mode = "WAN (NAT 2.0)";

            if (handle <= 0)
            {
                uint err20 = DevSdkHelper.NET_SDK_GetLastError();
                _logger.LogWarning($"[P2P-LOGIN] NAT 2.0 failed (Error: {err20}). Trying NAT 1.0 fallback...");

                // Attempt NAT 1.0 (d2.autonat.com)
                string nat1Server = "d2.autonat.com";
                ushort nat1Port = 20002;
                _logger.LogInformation($"[P2P-LOGIN] Step 3: Calling SDK LoginEx(NAT 1.0) for SN: {serialNumber} via {nat1Server}");
                
                DevSdkHelper.NET_SDK_SetNat2Addr(nat1Server, nat1Port);
                handle = DevSdkHelper.NET_SDK_LoginEx(nat1Server, nat1Port, username, password, ref deviceInfo, NET_SDK_CONNECT_TYPE.NET_SDK_CONNECT_NAT, serialNumber);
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
    }
}
