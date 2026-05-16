using TvtBridge.Models;
using TvtBridge.Services;
using Microsoft.AspNetCore.Mvc;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/device")]
    public class DeviceController : ControllerBase
    {
        private readonly ITvtDeviceService _deviceService;
        private readonly IDeviceManager _deviceManager;
        private readonly INatDeviceService _natDeviceService;
        private readonly ISdkSessionManager _sdkSessionManager;
        private readonly ILogger<DeviceController> _logger;

        public DeviceController(ITvtDeviceService deviceService, IDeviceManager deviceManager, INatDeviceService natDeviceService, ISdkSessionManager sdkSessionManager, ILogger<DeviceController> logger)
        {
            _deviceService = deviceService;
            _deviceManager = deviceManager;
            _natDeviceService = natDeviceService;
            _sdkSessionManager = sdkSessionManager;
            _logger = logger;
        }

        [HttpPost("test-p2p-login")]
        public async Task<ActionResult> TestP2PLogin([FromBody] P2PTestRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SerialNumber))
                return BadRequest(new { success = false, message = "Serial number is required" });

            _logger.LogInformation($"[Diagnostic] Testing P2P Login for SN: {request.SerialNumber}");
            var result = await _sdkSessionManager.LoginBySerialAsync(request.SerialNumber, request.Username, request.Password);

            return Ok(new
            {
                success = result.Success,
                sdkHandle = result.Handle,
                sdkError = result.Handle <= 0 ? DevSdkByCS.DevSdkHelper.NET_SDK_GetLastError() : 0,
                natServerUsed = result.Message,
                message = result.Success ? "Login Success" : result.Message
            });
        }

        public class P2PTestRequest
        {
            public string SerialNumber { get; set; } = "";
            public string Username { get; set; } = "admin";
            public string Password { get; set; } = "";
        }

        /// <summary>
        /// Login to a TVR/NVR device
        /// </summary>
        [HttpPost("login")]
        public async Task<ActionResult<ApiResponse<DeviceLoginResponse>>> Login([FromBody] DeviceLoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.IpAddress))
                return BadRequest(ApiResponse<DeviceLoginResponse>.Error("IP address is required"));

            var (success, sessionId, message, channelCount) = await _deviceService.LoginAsync(
                request.IpAddress, request.Port, request.Username, request.Password, request.ConnectTimeout, false, request.CloudId ?? "");

            if (!success)
                return Unauthorized(ApiResponse<DeviceLoginResponse>.Error(message));

            var deviceInfo = await _deviceService.GetDeviceInfoAsync(sessionId);
            // If GetDeviceInfoAsync returns null (highly unlikely with our new fix), construct basic info using channelCount
            if (deviceInfo == null && channelCount > 0)
            {
                deviceInfo = new DeviceInfo
                {
                    ChannelCount = channelCount,
                    DeviceName = "TVT Device",
                    DeviceType = "NVR",
                    SerialNumber = "Unknown",
                    FirmwareVersion = "1.0",
                    Channels = new List<ChannelInfo>()
                };
            }

            var response = new DeviceLoginResponse
            {
                Success = true,
                Message = "Login successful",
                SessionId = sessionId,
                Device = deviceInfo
            };

            return Ok(ApiResponse<DeviceLoginResponse>.Ok(response, "Login successful"));
        }

        /// <summary>
        /// Logout and close device session
        /// </summary>
        [HttpPost("logout")]
        public async Task<ActionResult<ApiResponse<object>>> Logout([FromQuery] string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return BadRequest(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _deviceService.LogoutAsync(sessionId);

            if (!success)
                return BadRequest(ApiResponse<object>.Error(message));

            return Ok(ApiResponse<object>.Ok(new { }, message));
        }

        /// <summary>
        /// Get device information (requires active session)
        /// </summary>
        [HttpGet("info")]
        public async Task<ActionResult<ApiResponse<DeviceInfo>>> GetDeviceInfo([FromQuery] string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<DeviceInfo>.Error("Session ID is required"));

            var deviceInfo = await _deviceService.GetDeviceInfoAsync(sessionId);

            if (deviceInfo == null)
                return Unauthorized(ApiResponse<DeviceInfo>.Error("Invalid or expired session"));

            return Ok(ApiResponse<DeviceInfo>.Ok(deviceInfo, "Device info retrieved"));
        }

        /// <summary>
        /// Get list of channels for a device
        /// </summary>
        [HttpGet("channels")]
        public ActionResult<ApiResponse<List<ChannelInfo>>> GetChannels([FromQuery] string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<List<ChannelInfo>>.Error("Session ID is required"));

            var channels = _deviceService.GetChannelList(sessionId);
            return Ok(ApiResponse<List<ChannelInfo>>.Ok(channels, "Channels retrieved"));
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet("health")]
        public ActionResult<ApiResponse<object>> Health()
        {
            return Ok(ApiResponse<object>.Ok(
                new { Status = "OK", Timestamp = DateTime.UtcNow },
                "Bridge is healthy"));
        }

        /// <summary>
        /// Get storage/disk information for the device
        /// </summary>
        [HttpGet("storage")]
        public ActionResult<ApiResponse<StorageInfo>> GetStorage([FromQuery] string sessionId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<StorageInfo>.Error("Session ID is required"));

            var session = _deviceService.GetSessionInfo(sessionId);
            if (session == null)
                return Unauthorized(ApiResponse<StorageInfo>.Error("Invalid or expired session"));

            // Retrieve storage info via SDK
            var storage = _deviceService.GetStorageInfo(sessionId);

            // Fallback: return empty or basic check if SDK call failed or no disks
            if (storage == null)
            {
                storage = new StorageInfo
                {
                    TotalDisks = 0,
                    Disks = new List<DiskInfo>()
                };
            }

            return Ok(ApiResponse<StorageInfo>.Ok(storage, "Storage info retrieved"));
        }
        [HttpGet("lan-search")]
        public async Task<ActionResult<ApiResponse<List<LanDeviceInfo>>>> LanSearch([FromQuery] int timeout = 3, [FromQuery] string? ownerId = null)
        {
            try
            {
                _logger.LogInformation($"[LanSearch] Discovery started by ownerId: {ownerId ?? "Global"}");
                
                // Perform actual network discovery via SDK
                var discovered = await _deviceService.DiscoverDevicesAsync(timeout);
                
                // Tag discovered devices with the ownerId so if they are 'added', they go to the right user
                foreach(var dev in discovered) { dev.OwnerId = ownerId; }

                return Ok(ApiResponse<List<LanDeviceInfo>>.Ok(discovered, $"Found {discovered.Count} devices on network"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Network discovery failed");
                return StatusCode(500, ApiResponse<List<LanDeviceInfo>>.Error("Discovery failed"));
            }
        }

        [HttpPost("add-nat")]
        public async Task<ActionResult<ApiResponse<NatAddResult>>> AddNatDevice([FromBody] NatAddRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SerialNumber))
                return BadRequest(ApiResponse<NatAddResult>.Error("Serial number is required"));

            var result = await _natDeviceService.AddDeviceBySerialAsync(request.SerialNumber, request.Username, request.Password, request.VerificationCode ?? "", request.OwnerId);

            if (!result.Success)
                return BadRequest(ApiResponse<NatAddResult>.Error(result.Message));

            return Ok(ApiResponse<NatAddResult>.Ok(result, "Device added successfully via NAT"));
        }
    }

    public class NatAddRequest
    {
        public string SerialNumber { get; set; } = "";
        public string Username { get; set; } = "admin";
        public string Password { get; set; } = "";
        public string? VerificationCode { get; set; }
        public string? OwnerId { get; set; }
    }
}
