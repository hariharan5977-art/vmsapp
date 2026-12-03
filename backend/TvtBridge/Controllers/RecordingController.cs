using TvtBridge.Models;
using TvtBridge.Services;
using Microsoft.AspNetCore.Mvc;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecordingController : ControllerBase
    {
        private readonly ITvtRecordingService _recordingService;
        private readonly ILogger<RecordingController> _logger;

        public RecordingController(ITvtRecordingService recordingService, ILogger<RecordingController> logger)
        {
            _recordingService = recordingService;
            _logger = logger;
        }

        /// <summary>
        /// Search for recorded files
        /// </summary>
        [HttpPost("search")]
        public async Task<ActionResult<ApiResponse<List<RecordingFileInfo>>>> SearchRecordings(
            [FromQuery] string sessionId,
            [FromBody] RecordingSearchRequest request)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<List<RecordingFileInfo>>.Error("Session ID is required"));

            var (success, files, message) = await _recordingService.SearchRecordingsAsync(sessionId, request);

            if (!success)
                return BadRequest(ApiResponse<List<RecordingFileInfo>>.Error(message));

            return Ok(ApiResponse<List<RecordingFileInfo>>.Ok(files, message));
        }

        /// <summary>
        /// Get playback URL for time range
        /// </summary>
        [HttpGet("playback-url")]
        public async Task<ActionResult<ApiResponse<PlaybackUrlResponse>>> GetPlaybackUrl(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] string startTime,
            [FromQuery] string endTime)
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<PlaybackUrlResponse>.Error("Session ID is required"));

            if (!DateTime.TryParse(startTime, out var start) || !DateTime.TryParse(endTime, out var end))
                return BadRequest(ApiResponse<PlaybackUrlResponse>.Error("Invalid date format. Use ISO 8601"));

            var (success, playbackUrl, message) = await _recordingService.GetPlaybackUrlAsync(
                sessionId, channelId, start, end);

            if (!success)
                return BadRequest(ApiResponse<PlaybackUrlResponse>.Error(message));

            var response = new PlaybackUrlResponse
            {
                Success = true,
                Message = message,
                PlaybackUrl = playbackUrl,
                ChannelId = channelId,
                StartTime = start,
                EndTime = end
            };

            return Ok(ApiResponse<PlaybackUrlResponse>.Ok(response, message));
        }

        /// <summary>
        /// Get download URL for recording file
        /// </summary>
        [HttpGet("download-url")]
        public async Task<ActionResult<ApiResponse<object>>> GetDownloadUrl(
            [FromQuery] string sessionId,
            [FromQuery] string fileId,
            [FromQuery] string filename = "recording")
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<object>.Error("Session ID is required"));

            var (success, downloadUrl, message) = await _recordingService.GetDownloadUrlAsync(
                sessionId, fileId, filename);

            if (!success)
                return BadRequest(ApiResponse<object>.Error(message));

            return Ok(ApiResponse<object>.Ok(
                new { DownloadUrl = downloadUrl, FileId = fileId },
                message));
        }

        /// <summary>
        /// Get recording dates available for a channel
        /// </summary>
        [HttpGet("recording-dates")]
        public async Task<ActionResult<ApiResponse<List<string>>>> GetRecordingDates(
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] string month) // Format: yyyy-MM
        {
            if (string.IsNullOrWhiteSpace(sessionId))
                return Unauthorized(ApiResponse<List<string>>.Error("Session ID is required"));

            DateTime monthDate;
            if (string.IsNullOrEmpty(month))
            {
                monthDate = DateTime.Now;
            }
            else
            {
                if (!DateTime.TryParse($"{month}-01", out monthDate))
                    return BadRequest(ApiResponse<List<string>>.Error("Invalid month format. Use yyyy-MM"));
            }

            var (success, dates, message) = await _recordingService.GetRecordingDatesAsync(sessionId, channelId, monthDate);

            if (!success)
                return BadRequest(ApiResponse<List<string>>.Error(message));

            return Ok(ApiResponse<List<string>>.Ok(dates, message));
        }
    }
}
