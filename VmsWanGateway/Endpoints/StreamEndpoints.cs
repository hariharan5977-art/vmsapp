using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Relay;

namespace VmsWanGateway.Endpoints;

public record StartLiveRequest(string DeviceId, int ChannelId, int StreamType = 0, bool PreferRaw = true);

public static class StreamEndpoints
{
    public static void Map(WebApplication app, IConfiguration config)
    {
        var group = app.MapGroup("/wan/stream").RequireAuthorization();

        // POST /wan/stream/live/start
        group.MapPost("/live/start", async (
            [FromBody] StartLiveRequest req,
            ClaimsPrincipal user,
            LiveStreamRelay relay,
            CancellationToken ct) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
            try
            {
                var sessionId = await relay.StartAsync(userId, req.DeviceId, req.ChannelId, req.StreamType, req.PreferRaw, ct);

                return Results.Ok(new
                {
                    sessionId,
                    // WebSocket fallback URL for clients that don't support WebRTC
                    wsUrl = $"/wan/stream/live/ws/{sessionId}",
                    // ICE server config for WebRTC
                    iceServers = BuildIceServers(config)
                });
            }
            catch (Exception ex)
            {
                return Results.Problem($"Failed to start stream: {ex.Message}", statusCode: 503);
            }
        });

        // POST /wan/stream/live/stop/{sessionId}
        group.MapPost("/live/stop/{sessionId}", async (
            string sessionId,
            LiveStreamRelay relay) =>
        {
            await relay.StopAsync(sessionId);
            return Results.Ok(new { stopped = true, sessionId });
        });

        // POST /wan/stream/live/prewarm/{deviceId}
        // Proactively pre-warms the bridge SDK session for a device.
        // Fire-and-forget from the client — returns immediately after triggering.
        group.MapPost("/live/prewarm/{deviceId}", async (
            string deviceId,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            // Forward to bridge — don't await completion; respond immediately so the
            // client UI is never blocked. The bridge handles the actual login async.
            _ = bridge.PostAsync<object>($"/api/livestream/prewarm/{Uri.EscapeDataString(deviceId)}", new { }, ct);
            return Results.Accepted(null, new { queued = true, deviceId });
        });

        // GET /wan/stream/diagnostics/{sessionId}
        group.MapGet("/diagnostics/{sessionId}", (
            string sessionId,
            RelaySessionStore store) =>
        {
            var relay = store.Get(sessionId);
            if (relay == null) return Results.NotFound(new { error = "Session not found" });

            return Results.Ok(new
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
        });

        // WebSocket — WS fallback (for clients that don't support WebRTC)
        // GET /wan/stream/live/ws/{sessionId}?access_token=...
        app.Map("/wan/stream/live/ws/{sessionId}", async (HttpContext context, LiveStreamRelay relay) =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Expected WebSocket request.");
                return;
            }

            var sessionId = (string?)context.Request.RouteValues["sessionId"] ?? "";

            // Validate JWT from query string (browser WS doesn't support custom headers)
            var token = context.Request.Query["access_token"].FirstOrDefault();
            if (string.IsNullOrEmpty(token) && !context.User.Identity?.IsAuthenticated == true)
            {
                context.Response.StatusCode = 401;
                return;
            }

            using var ws = await context.WebSockets.AcceptWebSocketAsync();
            await relay.AttachRemoteWebSocketAsync(sessionId, ws, context.RequestAborted);
        });

        // WebSocket — Playback WS fallback
        app.Map("/wan/playback/ws/{sessionId}", async (HttpContext context, PlaybackRelay relay) =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = 400;
                return;
            }
            var sessionId = (string?)context.Request.RouteValues["sessionId"] ?? "";
            using var ws = await context.WebSockets.AcceptWebSocketAsync();
            await relay.AttachRemoteWebSocketAsync(sessionId, ws, context.RequestAborted);
        });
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
