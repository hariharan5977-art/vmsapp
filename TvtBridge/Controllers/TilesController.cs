using Microsoft.AspNetCore.Mvc;
using TvtBridge.Services;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/tiles")]
    public class TilesController : ControllerBase
    {
        private readonly IWindowService _windowService;
        private readonly ITvtLiveStreamService _streamService;
        private readonly ILogger<TilesController> _logger;

        public TilesController(IWindowService windowService, ITvtLiveStreamService streamService, ILogger<TilesController> logger)
        {
            _windowService = windowService;
            _streamService = streamService;
            _logger = logger;
        }

        [HttpPost("layout")]
        public IActionResult SyncLayout([FromBody] List<TileLayout> layouts)
        {
            _windowService.UpdateLayout(layouts);
            return Ok(new { success = true });
        }

        [HttpPost("layout-single")]
        public IActionResult SyncSingleLayout([FromBody] TileLayout layout)
        {
            _windowService.UpdateLayout(new List<TileLayout> { layout });
            return Ok(new { success = true });
        }

        [HttpPost("live/talk/start")]
        public async Task<IActionResult> StartTalk([FromBody] string tileId)
        {
            var result = await _streamService.StartTalkAsync(tileId);
            if (result.Success) return Ok(new { success = true });
            return StatusCode(500, new { success = false, message = result.Message });
        }

        [HttpPost("live/talk/stop")]
        public async Task<IActionResult> StopTalk([FromBody] string tileId)
        {
            await _streamService.StopTalkAsync(tileId);
            return Ok(new { success = true });
        }

        [HttpPost("live/start")]
        public async Task<IActionResult> StartLive([FromBody] LiveStartRequest request)
        {
            try 
            {
                string parentHwnd = request.HwndHex ?? request.ParentHWnd;
                _logger.LogInformation($"[Tiles] Starting native overlay for Tile {request.TileId}, Ch {request.Channel}, Device={request.DeviceId}, HWND={parentHwnd}");
                
                await _streamService.StartLiveStreamAsync(
                    request.SessionId, 
                    request.DeviceId,
                    request.Channel, 
                    request.StreamType, 
                    request.TileId,
                    request.Path,
                    parentHwnd,
                    request.X, request.Y, request.W, request.H);
                
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Tiles] Failed to start native overlay: {ex.Message}");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("live/stop")]
        public async Task<IActionResult> StopLive([FromBody] string tileId)
        {
            _logger.LogInformation($"[Tiles] Stopping native overlay for Tile {tileId}");
            await _streamService.StopNativeStreamAsync(tileId);
            return Ok(new { success = true });
        }

        [HttpPost("live/stop-all")]
        [HttpPost("stop-all")]
        public async Task<IActionResult> StopAllLive()
        {
            _logger.LogWarning("[Tiles] Emergency stop all native overlays received");
            await _streamService.StopAllNativeStreamsAsync();
            return Ok(new { success = true });
        }

        [HttpGet("live/info")]
        public async Task<IActionResult> GetLiveInfo([FromQuery] string sessionId, [FromQuery] int channelId, [FromQuery] string deviceId = "")
        {
            try 
            {
                var channels = await _streamService.GetChannelsForSessionOrDeviceAsync(sessionId, deviceId);
                var channel = channels?.FirstOrDefault(c => c.ChannelId == channelId);
                
                if (channel == null) return NotFound(new { message = "Channel not found or session expired" });
                
                return Ok(new { 
                    rtspUrl = channel.RtspUrl,
                    channelName = channel.ChannelName,
                    online = channel.Online
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPost("live/volume")]
        public async Task<IActionResult> SetVolume([FromBody] TileVolumeRequest request)
        {
            await _streamService.SetVolumeAsync(request.TileId, request.Volume, request.Track);
            return Ok(new { success = true });
        }

        [HttpPost("playback/start")]
        public async Task<IActionResult> StartPlayback([FromBody] PlaybackStartRequest request)
        {
            try
            {
                _logger.LogInformation($"[Tiles] Starting native playback for Tile {request.TileId}, Ch {request.ChannelId}, Device={request.DeviceId}");
                
                string parentHwnd = request.HwndHex ?? request.ParentHWnd;
                
                // Create or get the window handle for the tile
                IntPtr hWnd = await _windowService.CreateWindowAsync(request.TileId, request.X, request.Y, request.W, request.H, parentHwnd);

                // Use the live stream service to manage the playback handle mapping if we want to reuse the stop logic,
                // but since playback is handled by ITvtPlaybackService, we should probably call that directly.
                // For simplicity and coherence, I'll add a method to TvtLiveStreamService or create a unified interface.
                // Let's assume we add StartPlaybackOverlayAsync to TvtLiveStreamService for now to keep Tile management in one place.
                
                await _streamService.StartPlaybackOverlayAsync(
                    request.SessionId,
                    request.DeviceId,
                    request.ChannelId,
                    request.StartTime,
                    request.EndTime,
                    request.StreamType,
                    request.TileId,
                    hWnd
                );

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Tiles] Failed to start native playback: {ex.Message}");
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost("playback/stop")]
        public async Task<IActionResult> StopPlayback([FromBody] string tileId)
        {
            _logger.LogInformation($"[Tiles] Stopping native playback for Tile {tileId}");
            await _streamService.StopNativeStreamAsync(tileId); // Can reuse stop for both live and playback
            return Ok(new { success = true });
        }

        [HttpPost("playback/pause")]
        public async Task<IActionResult> PausePlayback([FromBody] string tileId)
        {
            await _streamService.PausePlaybackAsync(tileId);
            return Ok(new { success = true });
        }

        [HttpPost("playback/resume")]
        public async Task<IActionResult> ResumePlayback([FromBody] string tileId)
        {
            await _streamService.ResumePlaybackAsync(tileId);
            return Ok(new { success = true });
        }

        [HttpPost("playback/seek")]
        public async Task<IActionResult> SeekPlayback([FromBody] TilePlaybackSeekRequest request)
        {
            await _streamService.SeekPlaybackAsync(request.TileId, request.Timestamp);
            return Ok(new { success = true });
        }

        [HttpPost("playback/speed")]
        public async Task<IActionResult> SetSpeed([FromBody] TilePlaybackSpeedRequest request)
        {
            await _streamService.SetSpeedPlaybackAsync(request.TileId, request.Speed);
            return Ok(new { success = true });
        }
    }

    public class TilePlaybackSeekRequest
    {
        public string TileId { get; set; } = "";
        public long Timestamp { get; set; }
    }

    public class TilePlaybackSpeedRequest
    {
        public string TileId { get; set; } = "";
        public int Speed { get; set; }
    }

    public class TileVolumeRequest
    {
        public string TileId { get; set; } = "";
        public int Volume { get; set; }
        public string Track { get; set; } = "main";
    }

    public class LiveStartRequest
    {
        public string TileId { get; set; } = "";
        public string DeviceId { get; set; } = "";
        public string SessionId { get; set; } = "";
        public int Channel { get; set; }
        public int StreamType { get; set; }
        public string Path { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
        public string ParentHWnd { get; set; } = "";
        public string HwndHex { get; set; } = "";
    }

    public class PlaybackStartRequest
    {
        public string TileId { get; set; } = "";
        public string DeviceId { get; set; } = "";
        public string SessionId { get; set; } = "";
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int StreamType { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
        public string ParentHWnd { get; set; } = "";
        public string HwndHex { get; set; } = "";
    }
}
