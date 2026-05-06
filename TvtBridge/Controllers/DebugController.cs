using Microsoft.AspNetCore.Mvc;

namespace TvtBridge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DebugController : ControllerBase
    {
        /// <summary>
        /// Return loaded assemblies and types for the SDK wrapper (DevSdkByCS) to help implementation.
        /// </summary>
        [HttpGet("sdktypes")]
        public ActionResult<object> GetSdkTypes()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => (Assembly: a, Name: a.GetName().Name))
                .Where(pair => pair.Name != null && (pair.Name.Contains("DevSdkByCS", StringComparison.OrdinalIgnoreCase) || pair.Name.Contains("DVR_NET_SDK", StringComparison.OrdinalIgnoreCase)))
                .Select(pair => new
                {
                    Name = pair.Name,
                    FullName = pair.Assembly.GetName().FullName,
                    Types = pair.Assembly.GetTypes().Select(t => new
                    {
                        TypeName = t.FullName,
                        Methods = t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static)
                                    .Select(m => new { m.Name, Parameters = m.GetParameters().Select(p => p.ParameterType.FullName) })
                    })
                }).ToList();

            if (!assemblies.Any())
                return NotFound(new { Message = "SDK wrapper assembly not found in AppDomain." });

            return Ok(assemblies);
        }

        [HttpGet("fix-device")]
        public async Task<ActionResult> FixDevice([FromQuery] string sn, [FromQuery] string? pwd, [FromServices] TvtBridge.Services.IDeviceManager deviceManager)
        {
            var device = deviceManager.GetAll().FirstOrDefault(d => d.CloudId == sn);
            if (device == null) return NotFound(new { success = false, message = "Device not found" });

            bool updated = false;
            if (device.ConnectionMode != "p2p" || !string.IsNullOrEmpty(device.IpAddress))
            {
                device.ConnectionMode = "p2p";
                device.IpAddress = ""; // Clear IP to force SN logic
                updated = true;
            }

            if (!string.IsNullOrEmpty(pwd))
            {
                device.Password = pwd;
                updated = true;
            }

            if (updated)
            {
                deviceManager.Update(device.Id, device);
                return Ok(new { success = true, message = "Device updated", device });
            }

            return Ok(new { success = true, message = "Device already correctly configured", device });
        }

        [HttpPost("fix-p2p")]
        public ActionResult FixAllP2P([FromServices] TvtBridge.Services.IDeviceManager deviceManager)
        {
            var devices = deviceManager.GetAll();
            int count = 0;
            foreach (var dev in devices)
            {
                if (!string.IsNullOrEmpty(dev.CloudId) && (dev.ConnectionMode == "lan" || string.IsNullOrEmpty(dev.ConnectionMode)))
                {
                    dev.ConnectionMode = "p2p";
                    deviceManager.Update(dev.Id, dev);
                    count++;
                }
            }
            return Ok(new { message = $"Updated {count} devices to P2P mode" });
        }
    }
}
