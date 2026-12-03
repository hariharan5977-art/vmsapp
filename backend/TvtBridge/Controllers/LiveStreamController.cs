using TvtBridge.Models;
using TvtBridge.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LiveStreamController : ControllerBase
    {
        private readonly ITvtLiveStreamService _liveService;
        private readonly IDeviceManager _deviceManager;
        private readonly ITvtDeviceService _deviceService;
        private readonly ILogger<LiveStreamController> _logger;

        public LiveStreamController(
            ITvtLiveStreamService liveService, 
            IDeviceManager deviceManager,
            ITvtDeviceService deviceService,
            ILogger<LiveStreamController> logger)
        {
            _liveService = liveService;
            _deviceManager = deviceManager;
            _deviceService = deviceService;
            _logger = logger;
        }

        /// <summary>
        /// Start SDK Live Stream (Debug/Test)
        /// </summary>
        [HttpPost("start")]
        public async Task<ActionResult<ApiResponse<object>>> StartStream(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] int streamType = 0,
            [FromQuery] string? tileId = null)
        {
            _logger.LogInformation($"[LiveStreamController] Hit Start: Session={sessionId} Ch={channelId} Type={streamType} Tile={tileId}");
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            try 
            {
                await _liveService.StartLiveStreamAsync(sessionId, string.Empty, channelId, streamType, tileId ?? "debug-tile");
                return Ok(ApiResponse<object>.Ok(new { Status = "Started", Channel = channelId }, "Live stream started"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to start live stream");
                return BadRequest(ApiResponse<object>.Error(ex.Message));
            }
        }

        /// <summary>
        /// Stop SDK Live Stream
        /// </summary>
        [HttpPost("stop")]
        public async Task<ActionResult<ApiResponse<object>>> StopStream([FromQuery] string sessionId)
        {
            try
            {
                await _liveService.StopLiveStreamAsync(sessionId);
                return Ok(ApiResponse<object>.Ok(new { Status = "Stopped" }, "Live stream stopped"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Error(ex.Message));
            }
        }



        /// <summary>
        /// WebSocket Endpoint for Two-Way Audio
        /// </summary>
        [Route("voice")]
        public async Task GetVoiceWs(
            [FromQuery] string? sessionId, 
            [FromQuery] string? deviceId,
            [FromQuery] int channelId)
        {
            if (HttpContext.WebSockets.IsWebSocketRequest)
            {
                string resolvedSessionId = sessionId ?? "";

                // Auto-login logic (reuse from GetStreamWs)
                if (string.IsNullOrEmpty(resolvedSessionId) && !string.IsNullOrEmpty(deviceId))
                {
                    var device = _deviceManager.GetById(deviceId);
                    if (device != null)
                    {
                        var (success, sid, _, _) = await _deviceService.LoginAsync(
                             device.IpAddress, device.Port, device.Username, device.Password, 5000, false, device.CloudId ?? "");
                        if (success) resolvedSessionId = sid;
                    }
                }

                if (string.IsNullOrEmpty(resolvedSessionId))
                {
                    HttpContext.Response.StatusCode = 400;
                    return;
                }

                using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
                await _liveService.HandleVoiceWebSocketAsync(webSocket, resolvedSessionId, channelId);
            }
            else
            {
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
        }

        /// <summary>
        /// WebSocket Endpoint for Video Live Streaming
        /// </summary>
        [Route("ws")]
        public async Task GetStreamWs(
            [FromQuery] string sessionId, 
            [FromQuery] string? deviceId,
            [FromQuery] int channelId,
            [FromQuery] int streamType = 0)
        {
            if (HttpContext.WebSockets.IsWebSocketRequest)
            {
                using var webSocket = await HttpContext.WebSockets.AcceptWebSocketAsync();
                await _liveService.HandleLiveWebSocketAsync(webSocket, sessionId, deviceId ?? string.Empty, channelId, streamType);
            }
            else
            {
                HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
        }

        /// <summary>
        /// Explicit Stop Session Endpoint
        /// </summary>
        [HttpPost("stopSession")]
        public async Task<IActionResult> StopStreamSession([FromQuery] string sessionId)
        {
            await _liveService.StopStreamSessionAsync(sessionId);
            return Ok(new { success = true });
        }

        /// <summary>
        /// Pre-warm: Proactively login to the device and cache the SDK session.
        /// Call this when the user selects a device (before clicking Play) to
        /// eliminate P2P login latency from the streaming startup path.
        /// </summary>
        [HttpPost("prewarm/{deviceId}")]
        public async Task<IActionResult> PreWarmDevice(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
                return BadRequest(new { success = false, message = "deviceId required" });

            bool ok = await _liveService.PreWarmSessionAsync(deviceId);
            return Ok(new { success = ok, deviceId });
        }
    }
}
