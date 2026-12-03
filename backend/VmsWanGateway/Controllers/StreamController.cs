using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Models;
using VmsWanGateway.Relay;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/stream")]
[Authorize]
public class StreamController : ControllerBase
{
    private readonly LiveStreamRelay _liveRelay;
    private readonly PlaybackRelay _playbackRelay;
    private readonly RelaySessionStore _store;
    private readonly TvtBridgeClient _bridge;
    private readonly IConfiguration _config;

    public StreamController(
        LiveStreamRelay liveRelay,
        PlaybackRelay playbackRelay,
        RelaySessionStore store,
        TvtBridgeClient bridge,
        IConfiguration config)
    {
        _liveRelay = liveRelay;
        _playbackRelay = playbackRelay;
        _store = store;
        _bridge = bridge;
        _config = config;
    }

    [HttpPost("live/start")]
    public async Task<IActionResult> StartLive([FromBody] StartLiveRequest req, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
        try
        {
            var sessionId = await _liveRelay.StartAsync(userId, req.DeviceId, req.ChannelId, req.StreamType, req.PreferRaw, ct);

            return Ok(new
            {
                sessionId,
                wsUrl = $"/wan/stream/live/ws/{sessionId}",
                iceServers = BuildIceServers(_config)
            });
        }
        catch (Exception ex)
        {
            return Problem($"Failed to start stream: {ex.Message}", statusCode: 503);
        }
    }

    [HttpPost("live/stop/{sessionId}")]
    public async Task<IActionResult> StopLive(string sessionId)
    {
        await _liveRelay.StopAsync(sessionId);
        return Ok(new { stopped = true, sessionId });
    }

    [HttpPost("live/prewarm/{deviceId}")]
    public IActionResult PrewarmLive(string deviceId, CancellationToken ct)
    {
        _ = _bridge.PostAsync<object>($"/api/livestream/prewarm/{Uri.EscapeDataString(deviceId)}", new { }, ct);
        return Accepted(new { queued = true, deviceId });
    }

    [HttpGet("diagnostics/{sessionId}")]
    public IActionResult GetDiagnostics(string sessionId)
    {
        var relay = _store.Get(sessionId);
        if (relay == null) return NotFound(new { error = "Session not found" });

        return Ok(new
        {
            relay.SessionId,
            relay.DeviceId,
            relay.Type,
            relay.BridgeState,
            relay.BytesTransferred,
            UptimeSeconds = (DateTime.UtcNow - relay.CreatedAt).TotalSeconds,
            TimeSinceFirstFrame = relay.FirstFrameReceivedAt.HasValue
                ? (DateTime.UtcNow - relay.FirstFrameReceivedAt.Value).TotalSeconds
                : 0,
            HasRemoteWebSocket = relay.RemoteWebSocket?.State == System.Net.WebSockets.WebSocketState.Open
        });
    }

    [HttpPost("playback/start")]
    public async Task<IActionResult> StartStreamPlayback([FromBody] PlaybackStartRequest req, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
        try
        {
            var sessionId = await _playbackRelay.StartAsync(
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

    private static object[] BuildIceServers(IConfiguration config)
    {
        var stun = config["Coturn:StunUrl"] ?? "stun:stun.l.google.com:19302";
        var turn = config["Coturn:TurnUrl"];
        var user = config["Coturn:TurnUsername"];
        var cred = config["Coturn:TurnCredential"];

        var list = new List<object>
        {
            new { urls = stun }
        };

        if (!string.IsNullOrEmpty(turn))
            list.Add(new { urls = turn, username = user, credential = cred });

        return list.ToArray();
    }
}
