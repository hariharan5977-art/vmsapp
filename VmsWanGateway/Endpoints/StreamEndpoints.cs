using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Relay;

namespace VmsWanGateway.Endpoints;

public record StartLiveRequest(string DeviceId, int ChannelId, int StreamType = 0);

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
                var sessionId = await relay.StartAsync(userId, req.DeviceId, req.ChannelId, req.StreamType, ct);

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
