using Microsoft.AspNetCore.Mvc;
using TvtBridge.Services;
using TvtBridge.Models;
using System.ComponentModel.DataAnnotations;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/playback")]
    public class PlaybackController : ControllerBase
    {
        private readonly ITvtPlaybackService _playbackService;
        private readonly ILogger<PlaybackController> _logger;

        public PlaybackController(ITvtPlaybackService playbackService, ILogger<PlaybackController> logger)
        {
            _playbackService = playbackService;
            _logger = logger;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchFiles(
            [FromQuery, Required] string sessionId,
            [FromQuery, Required] int channelId,
            [FromQuery, Required] DateTime startTime,
            [FromQuery, Required] DateTime endTime)
        {
            try
            {
                // DEBUG LOG
                try { System.IO.File.AppendAllText(@"d:\project\TvtBridge\search_debug.log", $"[Search] Req: Sess={sessionId}, Ch={channelId}, Start={startTime}, End={endTime}\n"); } catch {}

                var files = await _playbackService.FindFilesAsync(sessionId, channelId, startTime, endTime);
                return Ok(files);
            }
            catch (Exception ex)
            {
                try { System.IO.File.AppendAllText(@"d:\project\TvtBridge\search_debug.log", $"[Search] ERROR: {ex.Message}\n{ex.StackTrace}\n"); } catch {}
                _logger.LogError($"Search failed: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartPlayback([FromBody] StartPlaybackRequest request)
        {
            try
            {
                // Note: Providing IntPtr.Zero as hWnd means SDK might just decode but not render to a window, 
                // or we need to provide a window handle if we want the SDK to draw directly.
                // For a web-based playback, we usually need the SDK to give us callbacks with YUV/RGB data 
                // which we then stream. TvtPlaybackService.StartPlaybackAsync currently takes an hWnd.
                // If we want data callbacks, we need to implement NET_SDK_SetPlayDataCallBack in the service.
                // For now, let's assume we proceed with the current interface and refine for streaming later.

                long handle = await _playbackService.StartPlaybackAsync(
                    request.SessionId,
                    request.ChannelId,
                    request.StartTime,
                    request.EndTime,
                    IntPtr.Zero // No window handle for now
                );

                if (handle > 0)
                    return Ok(new { playbackHandle = handle.ToString() });
                else
                    return BadRequest(new { error = "Failed to start playback" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Start playback failed: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("start-stream")]
        public async Task<IActionResult> StartPlaybackStream([FromBody] StartPlaybackRequest request)
        {
            try
            {
                long handle = await _playbackService.StartPlaybackStreamAsync(
                    request.SessionId,
                    request.ChannelId,
                    request.StartTime,
                    request.EndTime,
                    request.StreamType
                );

                if (handle > 0)
                    return Ok(new { playbackHandle = handle.ToString() });
                else
                    return BadRequest(new { error = "Failed to start streaming" });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Start playback stream failed: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("stop")]
        public async Task<IActionResult> StopPlayback([FromBody] StopPlaybackRequest request)
        {
            try
            {
                await _playbackService.StopPlaybackAsync(request.PlaybackHandle);
                return Ok(new { message = "Playback stopped" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
        [HttpGet("search-month")]
        public async Task<IActionResult> SearchFilesByMonth(
            [FromQuery, Required] string sessionId,
            [FromQuery, Required] int channelId,
            [FromQuery, Required] DateTime month)
        {
            try
            {
                // Search day-by-day to avoid SDK limitations
                var start = new DateTime(month.Year, month.Month, 1);
                var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
                var allDates = new HashSet<string>();

                _logger.LogInformation($"SearchFilesByMonth: Ch={channelId}, Month={month:yyyy-MM}, Days={daysInMonth}");

                // Search each day individually for more reliable results
                for (int day = 1; day <= daysInMonth; day++)
                {
                    var dayStart = new DateTime(month.Year, month.Month, day, 0, 0, 0);
                    var dayEnd = new DateTime(month.Year, month.Month, day, 23, 59, 59);

                    try
                    {
                        var (success, files, msg) = await _playbackService.SearchRecordingsAsync(
                            sessionId,
                            new RecordingSearchRequest { ChannelId = channelId, StartTime = dayStart, EndTime = dayEnd }
                        );

                        if (success && files.Count > 0)
                        {
                            var dateStr = dayStart.ToString("yyyy-MM-dd");
                            allDates.Add(dateStr);
                            _logger.LogInformation($"  Day {day}: Found {files.Count} files");
                        }
                    }
                    catch (Exception dayEx)
                    {
                        _logger.LogWarning($"  Day {day}: Search failed - {dayEx.Message}");
                        // Continue with next day
                    }
                }

                var dates = allDates.OrderBy(d => d).ToList();
                _logger.LogInformation($"SearchFilesByMonth: Total {dates.Count} days with recordings");

                return Ok(new { dates });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Search month failed: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("days")]
        public async Task<IActionResult> GetPlaybackDays(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] DateTime month)
        {
            // Alias for search-month
            return await SearchFilesByMonth(sessionId, channelId, month);
        }

        [HttpGet("segments")]
        public async Task<IActionResult> GetPlaybackSegments(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] DateTime date)
        {
            try
            {
                var dayStart = date.Date;
                var dayEnd = dayStart.AddDays(1).AddSeconds(-1);

                var (success, files, msg) = await _playbackService.SearchRecordingsAsync(
                    sessionId,
                    new RecordingSearchRequest { ChannelId = channelId, StartTime = dayStart, EndTime = dayEnd }
                );

                if (!success) return BadRequest(new { error = msg });

                var segments = files.Select(f => new
                {
                    start = f.StartTime,
                    end = f.EndTime,
                    type = f.RecordingType.ToString().ToLower() // continuous, motion, etc
                }).ToList();

                return Ok(new { segments });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("download-start")]
        public async Task<IActionResult> DownloadClipStart([FromBody] DownloadClipRequest request)
        {
            try
            {
                string downloadDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Downloads");
                if (!Directory.Exists(downloadDir)) Directory.CreateDirectory(downloadDir);

                string safeName = $"Clip_{request.ChannelId}_{request.StartTime:yyyyMMdd_HHmmss}.mp4";
                string fullPath = Path.Combine(downloadDir, safeName);

                var (success, message, jobId) = await _playbackService.DownloadClipAsync(
                    request.SessionId,
                    request.ChannelId,
                    request.StartTime,
                    request.EndTime,
                    fullPath
                );

                if (success) return Ok(new { message, jobId });
                return BadRequest(new { error = message });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Download start failed: {ex.Message}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("download-status/{jobId}")]
        public async Task<IActionResult> GetDownloadStatus(string jobId)
        {
            try
            {
                int progress = await _playbackService.GetDownloadProgressAsync(jobId);
                return Ok(new { progress });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("download-file/{jobId}")]
        public async Task<IActionResult> GetDownloadFile(string jobId)
        {
            try
            {
                string? filePath = await _playbackService.GetDownloadFilePathAsync(jobId);
                if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
                {
                    return NotFound(new { error = "File not found or job invalid." });
                }

                // Return file stream, then we could delete it, but let's just return it for now
                var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                return File(fs, "video/mp4", Path.GetFileName(filePath));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("seek")]
        public async Task<IActionResult> SeekPlayback([FromBody] PlaybackSeekRequest request)
        {
            try
            {
                // NET_SDK_PLAYCTRL_SETPOS expects offset in seconds from start of file OR absolute time depending on SDK
                // For TVT, we use SETPOS with absolute timestamp for time-based playback
                var (success, message) = await _playbackService.ControlPlaybackAsync(request.PlaybackHandle, "seek", (int)request.Timestamp);
                if (success) return Ok(new { message });
                return BadRequest(new { error = message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("control")]
        public async Task<IActionResult> ControlPlayback([FromBody] PlaybackControlApiRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.SessionId))
                    return BadRequest("SessionId is required");

                if (TvtBridge.Middleware.StreamingWebSocketMiddleware.PlaybackSessionMap.TryGetValue(request.SessionId, out long handle))
                {
                    int speedOrPos = 0;
                    if (request.Action.Equals("seek", StringComparison.OrdinalIgnoreCase))
                    {
                        speedOrPos = (int)(request.SeekPosition ?? 0);
                    }
                    
                    var (success, message) = await _playbackService.ControlPlaybackAsync(handle, request.Action, speedOrPos);
                    if (success) return Ok(new { success = true, message });
                    return BadRequest(new { error = message });
                }
                return NotFound(new { error = $"Playback session {request.SessionId} not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("stop/{sessionId}")]
        public async Task<IActionResult> StopPlaybackSession(string sessionId)
        {
            try
            {
                if (string.IsNullOrEmpty(sessionId))
                    return BadRequest("SessionId is required");

                if (TvtBridge.Middleware.StreamingWebSocketMiddleware.PlaybackSessionMap.TryRemove(sessionId, out long handle))
                {
                    await _playbackService.StopPlaybackAsync(handle);
                }
                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    public class PlaybackControlApiRequest
    {
        public string SessionId { get; set; } = "";
        public string Action { get; set; } = "";
        public long? SeekPosition { get; set; }
    }

    public class DownloadClipRequest
    {
        [Required]
        public string SessionId { get; set; } = "";
        [Required]
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class PlaybackSeekRequest
    {
        public long PlaybackHandle { get; set; }
        public long Timestamp { get; set; } // Unix timestamp
    }

    public class StartPlaybackRequest
    {
        [Required]
        public string SessionId { get; set; } = string.Empty;
        [Required]
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int StreamType { get; set; } = 0; // 0 = Main stream, 1 = Sub stream
    }

    public class StopPlaybackRequest
    {
        public long PlaybackHandle { get; set; }
    }

    public class PlaybackControlRequest
    {
        public long PlaybackHandle { get; set; }
        public string Command { get; set; } = ""; // pause, resume, fast, slow
        public int Value { get; set; } // speed enum value
    }
}
