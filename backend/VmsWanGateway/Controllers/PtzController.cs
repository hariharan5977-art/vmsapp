using System.Net.Http.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Models;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/ptz")]
[Authorize]
public class PtzController : ControllerBase
{
    private readonly TvtBridgeClient _bridge;

    public PtzController(TvtBridgeClient bridge)
    {
        _bridge = bridge;
    }

    [HttpPost("control")]
    public async Task<IActionResult> Control([FromBody] PtzRequest req, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/ptz/control", JsonContent.Create(req), ct);
        return StatusCode((int)resp.StatusCode);
    }

    [HttpPost("preset/goto")]
    public async Task<IActionResult> PresetGoto([FromBody] PresetRequest req, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/ptz/preset/goto", JsonContent.Create(req), ct);
        return StatusCode((int)resp.StatusCode);
    }

    [HttpPost("preset/set")]
    public async Task<IActionResult> PresetSet([FromBody] PresetRequest req, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/ptz/preset/set", JsonContent.Create(req), ct);
        return StatusCode((int)resp.StatusCode);
    }
}
