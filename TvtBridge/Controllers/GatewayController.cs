using Microsoft.AspNetCore.Mvc;
using TvtBridge.Services;
using TvtBridge.Models;

namespace TvtBridge.Controllers
{
    /// <summary>
    /// Internal endpoints used by VmsWanGateway.
    /// These endpoints are NOT meant to be exposed directly to the internet — 
    /// they are only reachable from localhost (VmsWanGateway → TvtBridge).
    /// </summary>
    [ApiController]
    public class GatewayController : ControllerBase
    {
        private readonly IUserManager _userManager;
        private readonly ILogger<GatewayController> _logger;

        public GatewayController(IUserManager userManager, ILogger<GatewayController> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        /// <summary>
        /// Health check — VmsWanGateway HealthMonitorWorker pings this every 10 seconds.
        /// </summary>
        [HttpGet("api/health")]
        public IActionResult Health()
        {
            return Ok(new
            {
                status = "ok",
                service = "TvtBridge",
                timestamp = DateTime.UtcNow
            });
        }

        /// <summary>
        /// Authentication bridge: VmsWanGateway delegates login here.
        /// WanGateway validates credentials, then issues its own JWT.
        /// This endpoint should ONLY be reachable from localhost.
        /// </summary>
        [HttpPost("api/auth/login")]
        public IActionResult AuthLogin([FromBody] GatewayLoginRequest req)
        {
            // Reject if not from localhost and not via WanGateway (defense-in-depth)
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
            var isInternal = remoteIp.StartsWith("127.") || 
                             remoteIp == "::1" || 
                             remoteIp == "localhost" ||
                             Request.Headers["X-Internal-Source"] == "VmsWanGateway";

            if (!isInternal)
            {
                _logger.LogWarning("[GatewayAuth] Rejected login from untrusted IP: {ip}", remoteIp);
                return StatusCode(403, new { success = false, message = "Access denied." });
            }

            var user = _userManager.Authenticate(req.Username, req.Password);
            if (user == null)
            {
                _logger.LogWarning("[GatewayAuth] Failed authentication for: {u}", req.Username);
                return Unauthorized(new { success = false });
            }

            _logger.LogInformation("[GatewayAuth] WanGateway authenticated: {u}", user.Username);

            return Ok(new
            {
                success = true,
                userId = user.Id,
                roles = new[] { user.Role ?? "user" },
                deviceIds = Array.Empty<string>() // Populated from device permissions if needed
            });
        }
    }

    public record GatewayLoginRequest(string Username, string Password);
}
