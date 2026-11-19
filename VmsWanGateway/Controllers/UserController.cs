using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/user")]
[Authorize("AdminOnly")]
public class UserController : ControllerBase
{
    private readonly TvtBridgeClient _bridge;

    public UserController(TvtBridgeClient bridge)
    {
        _bridge = bridge;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] JsonNode body, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/user/register", JsonContent.Create(body), ct);
        Response.StatusCode = (int)resp.StatusCode;
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetList(CancellationToken ct)
    {
        var resp = await _bridge.ProxyGetAsync("/api/user/list", ct);
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUser(string id, [FromBody] JsonNode body, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPutAsync($"/api/user/{id}", JsonContent.Create(body), ct);
        Response.StatusCode = (int)resp.StatusCode;
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpPost("{id}/devices")]
    public async Task<IActionResult> AssignDevices(string id, [FromBody] JsonNode body, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync($"/api/user/{id}/devices", JsonContent.Create(body), ct);
        Response.StatusCode = (int)resp.StatusCode;
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(string id, CancellationToken ct)
    {
        var resp = await _bridge.ProxyDeleteAsync($"/api/user/{id}", ct);
        return StatusCode((int)resp.StatusCode);
    }
}
