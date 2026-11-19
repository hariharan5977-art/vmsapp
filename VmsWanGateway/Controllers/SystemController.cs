using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Models;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/system")]
public class SystemController : ControllerBase
{
    [HttpGet("update-check")]
    [AllowAnonymous]
    public IActionResult CheckUpdate()
    {
        return Ok(new UpdateCheckResponse(
            Success: true,
            Version: "1.4.5",
            ReleaseNotes: "System update v1.4.5: High-contrast Eye icon vector rendering & Login screen Confirm Password registration.",
            DownloadUrl: "/wan/system/download-update"
        ));
    }
}
