using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/device")]
[Authorize]
public class DeviceController : ControllerBase
{
    private readonly TvtBridgeClient _bridge;

    public DeviceController(TvtBridgeClient bridge)
    {
        _bridge = bridge;
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetList(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var path = string.IsNullOrEmpty(userId) ? "/api/device/list" : $"/api/device/list?ownerId={userId}";
        var resp = await _bridge.ProxyGetAsync(path, ct);
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpGet("{deviceId}/channels")]
    public async Task<IActionResult> GetChannels(string deviceId, CancellationToken ct)
    {
        var resp = await _bridge.ProxyGetAsync($"/api/device/{deviceId}/channels", ct);
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpGet("{deviceId}/status")]
    public async Task<IActionResult> GetStatus(string deviceId, CancellationToken ct)
    {
        var resp = await _bridge.ProxyGetAsync($"/api/device/{deviceId}/status", ct);
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpPost("add")]
    [Authorize("AdminOnly")]
    public async Task<IActionResult> AddDevice([FromBody] JsonNode body, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/device/add", JsonContent.Create(body), ct);
        Response.StatusCode = (int)resp.StatusCode;
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpPost("add-nat")]
    [Authorize("AdminOnly")]
    public async Task<IActionResult> AddNatDevice([FromBody] JsonNode body, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/device/add-nat", JsonContent.Create(body), ct);
        Response.StatusCode = (int)resp.StatusCode;
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpPut("{deviceId}")]
    [Authorize("AdminOnly")]
    public async Task<IActionResult> UpdateDevice(string deviceId, [FromBody] JsonNode body, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPutAsync($"/api/device/{deviceId}", JsonContent.Create(body), ct);
        return StatusCode((int)resp.StatusCode);
    }

    [HttpDelete("{deviceId}")]
    [Authorize("AdminOnly")]
    public async Task<IActionResult> DeleteDevice(string deviceId, CancellationToken ct)
    {
        var resp = await _bridge.ProxyDeleteAsync($"/api/device/{deviceId}", ct);
        return StatusCode((int)resp.StatusCode);
    }

    [HttpPost("{deviceId}/sync")]
    [Authorize("AdminOnly")]
    public async Task<IActionResult> SyncDevice(string deviceId, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync(
            $"/api/device/{deviceId}/sync",
            new StringContent("", System.Text.Encoding.UTF8, "application/json"), ct);
        return StatusCode((int)resp.StatusCode);
    }

    [HttpPost("reload")]
    [Authorize("AdminOnly")]
    public async Task<IActionResult> ReloadDevices(CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync(
            "/api/device/reload",
            new StringContent("", System.Text.Encoding.UTF8, "application/json"), ct);
        return StatusCode((int)resp.StatusCode);
    }
}
