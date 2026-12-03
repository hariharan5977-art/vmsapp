using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Models;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult GetHealth()
    {
        return Ok(new HealthResponse(
            Status: "ok",
            Service: "VmsWanGateway",
            Timestamp: DateTime.UtcNow
        ));
    }
}
