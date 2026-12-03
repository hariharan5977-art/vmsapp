using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TvtBridge.Models;
using DevSdkByCS;
using System.Text;

namespace TvtBridge.Services
{
    public interface INatDeviceService
    {
        Task<NatAddResult> AddDeviceBySerialAsync(string serialNumber, string username, string password, string verificationCode, string? ownerId = null);
    }

    public class NatDeviceService : INatDeviceService
    {
        private readonly ILogger<NatDeviceService> _logger;
        private readonly ISdkSessionManager _sessionManager;
        private readonly IDeviceManager _deviceManager;
        private readonly ITvtDeviceService _deviceService; // For ProbeChannels

        public NatDeviceService(
            ILogger<NatDeviceService> logger, 
            ISdkSessionManager sessionManager, 
            IDeviceManager deviceManager,
            ITvtDeviceService deviceService)
        {
            _logger = logger;
            _sessionManager = sessionManager;
            _deviceManager = deviceManager;
            _deviceService = deviceService;
        }

        public async Task<NatAddResult> AddDeviceBySerialAsync(string serialNumber, string username, string password, string verificationCode, string? ownerId = null)
        {
            // Sanitize Serial Number
            serialNumber = serialNumber.ToUpper().Trim();

            _logger.LogInformation($"[NAT-ADD] Starting add workflow for SN: {serialNumber}, OwnerId: {ownerId ?? "Default"}");

            if (string.IsNullOrWhiteSpace(serialNumber))
            {
                return new NatAddResult { Success = false, Message = "Serial number is required" };
            }

            // Create a temporary device object for login attempt
            var tempDevice = new SavedDevice
            {
                Name = $"Remote_{serialNumber}",
                CloudId = serialNumber,
                Username = username,
                Password = password,
                ConnectionMode = "p2p", // Rule 11: Set ConnectionMode to p2p
                IpAddress = "", // Rule 11: Keep IP blank
                Port = 6036, // Default SDK port
                OwnerId = ownerId
            };

            // 1. Try SDK Login
            var loginResult = await _sessionManager.LoginAsync(tempDevice, forceFresh: true);
            
            if (!loginResult.Success)
            {
                _logger.LogError($"[NAT-ADD] ❌ Verification failed: {loginResult.Message}");
                return new NatAddResult { Success = false, Message = loginResult.Message };
            }

            try
            {
                _logger.LogInformation($"[NAT-ADD] ✅ Verification successful. Fetching device info...");
                
                int handle = loginResult.Handle;
                var sdkInfo = loginResult.DeviceInfo ?? new NET_SDK_DEVICEINFO();

                // 2. Extract Device Metadata
                bool isIpc = sdkInfo.deviceType == (byte)NET_SDK_DEVICE_TYPE.NET_SDK_IPCAMERA;
                int channels = isIpc ? 1 : ((int)sdkInfo.localVideoInputNum > 0 ? (int)sdkInfo.localVideoInputNum : ((int)sdkInfo.videoInputNum > 0 ? (int)sdkInfo.videoInputNum : 32));
                string deviceType = isIpc ? "camera" : "nvr";
                string model = sdkInfo.szSN != null ? Encoding.UTF8.GetString(sdkInfo.szSN).TrimEnd('\0').Trim() : "Unknown";

                // 3. Probe Channels (Get real names)
                // We use a dummy session record for ProbeChannels
                var dummySession = new SessionInfo(handle, "p2p.tvt.com", 6036, username, password, DateTime.Now, channels, deviceType, serialNumber, "");
                var channelList = _deviceService.GetChannelListByHandle(handle, channels, deviceType);

                // 4. Save to Database
                tempDevice.Type = deviceType;
                tempDevice.Channels = channels;
                tempDevice.ChannelsList = channelList;
                tempDevice.Model = model;
                tempDevice.Status = "online";
                tempDevice.NatStatus = "Connected";
                tempDevice.EncryptedPassword = password; // Simple for now, update if real encryption is added

                _deviceManager.Add(tempDevice);
                _logger.LogInformation($"[NAT-ADD] 🚀 Device saved successfully with ID: {tempDevice.Id}");

                return new NatAddResult
                {
                    Success = true,
                    Message = "Device added successfully",
                    DeviceId = tempDevice.Id,
                    ChannelCount = channels,
                    DeviceType = deviceType,
                    Channels = channelList
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"[NAT-ADD] Error finalizing add: {ex.Message}");
                return new NatAddResult { Success = false, Message = $"Error finalizing: {ex.Message}" };
            }
            finally
            {
                // We DON'T logout here because we want to keep the session alive for immediate live view
                // _sessionManager.LogoutAsync(tempDevice.Id); 
            }
        }
    }
}
