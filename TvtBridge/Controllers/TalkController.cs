using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TvtBridge.Services;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TalkController : ControllerBase
    {
        private readonly ITvtTalkService _talkService;
        private readonly ILogger<TalkController> _logger;

        public TalkController(ITvtTalkService talkService, ILogger<TalkController> logger)
        {
            _talkService = talkService;
            _logger = logger;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartTalk([FromQuery] string sessionId, [FromQuery] int channel = 0)
        {
            if (string.IsNullOrEmpty(sessionId)) return BadRequest("Session ID required");

            _logger.LogInformation($"[API] Request to START talk for session {sessionId}, channel {channel}");
            var result = await _talkService.StartTalkAsync(sessionId, channel);
            
            if (result.Success)
                return Ok(new { success = true, message = result.Message });
            else
                return StatusCode(500, new { success = false, message = result.Message });
        }

        [HttpPost("stop")]
        public async Task<IActionResult> StopTalk([FromQuery] string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return BadRequest("Session ID required");

            _logger.LogInformation($"[API] Request to STOP talk for session {sessionId}");
            var result = await _talkService.StopTalkAsync(sessionId);
            
            return Ok(new { success = true, message = result.Message });
        }

        [HttpGet("status")]
        public IActionResult GetStatus([FromQuery] string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return BadRequest("Session ID required");
            
            bool isTalking = _talkService.IsTalking(sessionId);
            return Ok(new { success = true, isTalking = isTalking });
        }
    }
}
