using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TvtBridge.Services;
using DevSdkByCS;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly ITvtConfigService _configService;
        private readonly ITvtDeviceService _tvtService; // Use specific service interface


        public ConfigController(ITvtConfigService configService, ITvtDeviceService tvtService)
        {
            _configService = configService;
            _tvtService = tvtService;
        }

        private int GetUserId(string sessionId)
        {
            var session = _tvtService.GetSessionInfo(sessionId);
            if (session == null) throw new System.ArgumentException("Invalid or expired Session ID");
            return (int)session.Handle;
        }

        [HttpGet("motion/{channel}")]
        public async Task<IActionResult> GetMotionConfig(int channel, [FromQuery] string sessionId)
        {
            try
            {
                var config = await _configService.GetConfigAsync<DD_MOTION_CONFIG>(GetUserId(sessionId), channel, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_MOTION_SETUP);
                return Ok(config);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("motion/{channel}")]
        public async Task<IActionResult> SetMotionConfig(int channel, [FromQuery] string sessionId, [FromBody] DD_MOTION_CONFIG config)
        {
            try
            {
                config.iSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(DD_MOTION_CONFIG));
                await _configService.SetConfigAsync(GetUserId(sessionId), channel, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_MOTION_SETUP, config);
                return Ok();
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("sensor/{channel}")]
        public async Task<IActionResult> GetSensorConfig(int channel, [FromQuery] string sessionId)
        {
            try
            {
                var config = await _configService.GetConfigAsync<DD_SENSOR_CONFIG>(GetUserId(sessionId), channel, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_SENSOR_SETUP);
                return Ok(config);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("sensor/{channel}")]
        public async Task<IActionResult> SetSensorConfig(int channel, [FromQuery] string sessionId, [FromBody] DD_SENSOR_CONFIG config)
        {
            try
            {
                config.iSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(DD_SENSOR_CONFIG));
                await _configService.SetConfigAsync(GetUserId(sessionId), channel, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_SENSOR_SETUP, config);
                return Ok();
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("smartvfd/{channel}")]
        public async Task<IActionResult> GetSmartVfdConfig(int channel, [FromQuery] string sessionId)
        {
            try
            {
                var config = await _configService.GetConfigAsync<DD_SMART_VFD_CONFIG>(GetUserId(sessionId), channel, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_SMART_VFD);
                return Ok(config);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("smartvfd/{channel}")]
        public async Task<IActionResult> SetSmartVfdConfig(int channel, [FromQuery] string sessionId, [FromBody] DD_SMART_VFD_CONFIG config)
        {
            try
            {
                config.iSize = (uint)System.Runtime.InteropServices.Marshal.SizeOf(typeof(DD_SMART_VFD_CONFIG));
                await _configService.SetConfigAsync(GetUserId(sessionId), channel, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_SMART_VFD, config);
                return Ok();
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("network/ip")]
        public async Task<IActionResult> GetNetworkIpConfig([FromQuery] string sessionId)
        {
            try
            {
                var config = await _configService.GetConfigAsync<DD_NETWORK_IP_CONFIG>(GetUserId(sessionId), 0, DD_CONFIG_ITEM_ID.DD_CONFIG_ITEM_NETWORK_IP);
                return Ok(config);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Set Network IP is risky, maybe skip POST for now or be careful.
    }
}
