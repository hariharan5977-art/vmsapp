using TvtBridge.Models;
using TvtBridge.Services;
using Microsoft.AspNetCore.Mvc;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PtzController : ControllerBase
    {
        private readonly ITvtPtzService _ptzService;
        private readonly ILogger<PtzController> _logger;

        public PtzController(ITvtPtzService ptzService, ITvtDeviceService deviceService, ILogger<PtzController> logger)
        {
            _ptzService = ptzService;
            _deviceService = deviceService;
            _logger = logger;
        }

        private readonly ITvtDeviceService _deviceService;

        /// <summary>
        /// Execute PTZ control command
        /// </summary>
        [HttpPost("control")]
        public async Task<ActionResult<ApiResponse<object>>> Control(
            [FromQuery] string? sessionId,
            [FromBody] PtzControlRequest request)
        {
            string finalSessionId = sessionId ?? "";
            
            if (string.IsNullOrWhiteSpace(finalSessionId) && !string.IsNullOrWhiteSpace(request.DeviceId))
            {
                var r = await _deviceService.GetOrCreateSessionAsync(request.DeviceId);
                if (r.Success) finalSessionId = r.SessionId;
            }

            if (string.IsNullOrWhiteSpace(finalSessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID or Device ID is required"));

            PtzCommand cmd = PtzCommand.Stop;
            if (request.Action != "stop")
            {
                cmd = MapStringToPtzCommand(request.Command);
            }

            var (success, message) = await _ptzService.ControlPtzAsync(
                finalSessionId, request.ChannelId, cmd, request.Speed);

            if (!success)
                return BadRequest(ApiResponse<object>.Error(message));

            return Ok(ApiResponse<object>.Ok(new { Command = request.Command }, message));
        }

        private PtzCommand MapStringToPtzCommand(string? cmdStr)
        {
            if (string.IsNullOrEmpty(cmdStr)) return PtzCommand.Stop;
            return cmdStr.ToLowerInvariant() switch
            {
                "up" => PtzCommand.Up,
                "down" => PtzCommand.Down,
                "left" => PtzCommand.Left,
                "right" => PtzCommand.Right,
                "zoom_in" or "zoomin" => PtzCommand.ZoomIn,
                "zoom_out" or "zoomout" => PtzCommand.ZoomOut,
                "focus_near" or "focusnear" => PtzCommand.FocusNear,
                "focus_far" or "focusfar" => PtzCommand.FocusFar,
                "iris_open" or "irisopen" => PtzCommand.IrisOpen,
                "iris_close" or "irisclose" => PtzCommand.IrisClose,
                _ => PtzCommand.Stop
            };
        }

        /// <summary>
        /// Pan up
        /// </summary>
        [HttpPost("up")]
        public async Task<ActionResult<ApiResponse<object>>> PanUp(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int speed = 5,
            [FromQuery] int duration = 500)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.Up, speed);

            if (!success)
                return BadRequest(ApiResponse<object>.Error(message));

            return Ok(ApiResponse<object>.Ok(new { Command = "Up" }, message));
        }

        /// <summary>
        /// Pan down
        /// </summary>
        [HttpPost("down")]
        public async Task<ActionResult<ApiResponse<object>>> PanDown(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int speed = 5)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.Down, speed);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "Down" }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        /// <summary>
        /// Pan left
        /// </summary>
        [HttpPost("left")]
        public async Task<ActionResult<ApiResponse<object>>> PanLeft(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int speed = 5)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.Left, speed);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "Left" }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        /// <summary>
        /// Pan right
        /// </summary>
        [HttpPost("right")]
        public async Task<ActionResult<ApiResponse<object>>> PanRight(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int speed = 5)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.Right, speed);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "Right" }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        /// <summary>
        /// Zoom in
        /// </summary>
        [HttpPost("zoom-in")]
        public async Task<ActionResult<ApiResponse<object>>> ZoomIn(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int speed = 5)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.ZoomIn, speed);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "ZoomIn" }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        /// <summary>
        /// Zoom out
        /// </summary>
        [HttpPost("zoom-out")]
        public async Task<ActionResult<ApiResponse<object>>> ZoomOut(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int speed = 5)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.ZoomOut, speed);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "ZoomOut" }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        /// <summary>
        /// Stop all PTZ movement
        /// </summary>
        [HttpPost("stop")]
        public async Task<ActionResult<ApiResponse<object>>> Stop(
            [FromQuery] string sessionId,
            [FromQuery] int channelId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                sessionId, channelId, PtzCommand.Stop);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "Stop" }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        /// <summary>
        /// Get list of PTZ presets
        /// </summary>
        [HttpGet("presets")]
        public async Task<ActionResult<ApiResponse<List<string>>>> GetPresets(
            [FromQuery] string sessionId,
            [FromQuery] int channelId)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<List<string>>.Error("Session ID is required"));

            var (success, presets, message) = await _ptzService.GetPresetsAsync(sessionId, channelId);

            return success
                ? Ok(ApiResponse<List<string>>.Ok(presets, message))
                : BadRequest(ApiResponse<List<string>>.Error(message));
        }

        /// <summary>
        /// Go to preset
        /// </summary>
        [HttpPost("goto-preset")]
        public async Task<ActionResult<ApiResponse<object>>> GotoPreset(
            [FromQuery] string? sessionId,
            [FromBody] PresetRequest request)
        {
            string finalSessionId = sessionId ?? "";
            if (string.IsNullOrWhiteSpace(finalSessionId) && !string.IsNullOrWhiteSpace(request.DeviceId))
            {
                var r = await _deviceService.GetOrCreateSessionAsync(request.DeviceId);
                if (r.Success) finalSessionId = r.SessionId;
            }

            if (string.IsNullOrWhiteSpace(finalSessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID or Device ID is required"));

            var (success, message) = await _ptzService.ControlPtzAsync(
                finalSessionId, request.ChannelId, PtzCommand.PresetGoto, presetId: request.PresetId);

            return success
                ? Ok(ApiResponse<object>.Ok(new { Command = "PresetGoto", PresetId = request.PresetId }, message))
                : BadRequest(ApiResponse<object>.Error(message));
        }

        public record PresetRequest(string? DeviceId, int ChannelId, int PresetId);
    }
}
