using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Models;
using VmsWanGateway.Relay;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/playback")]
[Authorize]
public class PlaybackController : ControllerBase
{
    private readonly PlaybackRelay _relay;
    private readonly TvtBridgeClient _bridge;

    public PlaybackController(PlaybackRelay relay, TvtBridgeClient bridge)
    {
        _relay = relay;
        _bridge = bridge;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string sessionId,
        [FromQuery] int channelId,
        [FromQuery] string startTime,
        [FromQuery] string endTime,
        CancellationToken ct)
    {
        var url = $"/api/playback/search?sessionId={Uri.EscapeDataString(sessionId)}&channelId={channelId}&startTime={Uri.EscapeDataString(startTime)}&endTime={Uri.EscapeDataString(endTime)}";
        var resp = await _bridge.ProxyGetAsync(url, ct);
        var content = await resp.Content.ReadAsStreamAsync(ct);
        return File(content, "application/json");
    }

    [HttpPost("start")]
    public async Task<IActionResult> StartPlayback([FromBody] PlaybackStartRequest req, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
        try
        {
            var sessionId = await _relay.StartAsync(
                userId, req.DeviceId, req.ChannelId, req.StartTime, req.EndTime, req.Speed, ct);

            return Ok(new
            {
                sessionId,
                wsUrl = $"/wan/playback/ws/{sessionId}"
            });
        }
        catch (Exception ex)
        {
            return Problem($"Failed to start playback: {ex.Message}", statusCode: 503);
        }
    }

    [HttpPost("control")]
    public async Task<IActionResult> Control([FromBody] PlaybackControlRequest req, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/playback/control", JsonContent.Create(req), ct);
        return StatusCode((int)resp.StatusCode);
    }

    [HttpPost("stop/{sessionId}")]
    public async Task<IActionResult> Stop(string sessionId)
    {
        await _relay.StopAsync(sessionId);
        return Ok(new { stopped = true, sessionId });
    }

    [HttpPost("download-start")]
    public async Task<IActionResult> DownloadStart([FromBody] object req, CancellationToken ct)
    {
        var resp = await _bridge.ProxyPostAsync("/api/playback/download-start", JsonContent.Create(req), ct);
        var content = await resp.Content.ReadAsStringAsync(ct);
        return Content(content, "application/json");
    }

    [HttpGet("download-status/{jobId}")]
    public async Task<IActionResult> DownloadStatus(string jobId, CancellationToken ct)
    {
        var resp = await _bridge.ProxyGetAsync($"/api/playback/download-status/{jobId}", ct);
        var content = await resp.Content.ReadAsStringAsync(ct);
        return Content(content, "application/json");
    }

    [HttpGet("download-file/{jobId}")]
    public async Task<IActionResult> DownloadFile(string jobId, CancellationToken ct)
    {
        var resp = await _bridge.ProxyGetAsync($"/api/playback/download-file/{jobId}", ct);
        if (!resp.IsSuccessStatusCode)
        {
            return StatusCode((int)resp.StatusCode);
        }
        var stream = await resp.Content.ReadAsStreamAsync(ct);
        return File(stream, "video/mp4", $"clip_{jobId}.mp4");
    }
}
