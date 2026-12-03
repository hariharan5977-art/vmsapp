using Microsoft.AspNetCore.Mvc;
using TvtBridge.Services;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/alarms")]
    public class AlarmController : ControllerBase
    {
        private readonly ITvtAlarmService _alarmService;

        public AlarmController(ITvtAlarmService alarmService)
        {
            _alarmService = alarmService;
        }

        /// <summary>Get latest N alarm events.</summary>
        [HttpGet("latest")]
        public IActionResult GetLatestEvents([FromQuery] int count = 50)
        {
            var events = _alarmService.GetLatestEvents(count);
            return Ok(new { success = true, data = events });
        }

        /// <summary>
        /// Poll for all alarms with SequenceId > sinceId.
        /// Used by VmsWanGateway AlarmForwardWorker to stream events to remote clients.
        /// Returns an empty array (not 404) when no new alarms exist.
        /// </summary>
        [HttpGet("since/{sinceId:long}")]
        public IActionResult GetSince(long sinceId)
        {
            var events = _alarmService.GetSince(sinceId);
            return Ok(events);
        }
    }
}
