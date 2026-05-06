using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Relay;

namespace VmsWanGateway.Endpoints;

public record PlaybackSearchRequest(string DeviceId, int ChannelId, DateTime StartTime, DateTime EndTime);
public record PlaybackStartRequest(string DeviceId, int ChannelId, DateTime StartTime, DateTime EndTime, int Speed = 1);
public record PlaybackControlRequest(string SessionId, string Action, long? SeekPosition);

public static class PlaybackEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/playback").RequireAuthorization();

        // POST /wan/playback/search
        group.MapPost("/search", async (
            [FromBody] PlaybackSearchRequest req,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/playback/search", JsonContent.Create(req), ct);
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        });

        // POST /wan/playback/start
        group.MapPost("/start", async (
            [FromBody] PlaybackStartRequest req,
            ClaimsPrincipal user,
            PlaybackRelay relay,
            CancellationToken ct) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "unknown";
            try
            {
                var sessionId = await relay.StartAsync(
                    userId, req.DeviceId, req.ChannelId, req.StartTime, req.EndTime, req.Speed, ct);

                return Results.Ok(new
                {
                    sessionId,
                    wsUrl = $"/wan/playback/ws/{sessionId}"
                });
            }
            catch (Exception ex)
            {
                return Results.Problem($"Failed to start playback: {ex.Message}", statusCode: 503);
            }
        });

        // POST /wan/playback/control  { sessionId, action, seekPosition }
        group.MapPost("/control", async (
            [FromBody] PlaybackControlRequest req,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/playback/control", JsonContent.Create(req), ct);
            return Results.StatusCode((int)resp.StatusCode);
        });

        // POST /wan/playback/stop/{sessionId}
        group.MapPost("/stop/{sessionId}", async (
            string sessionId,
            PlaybackRelay relay,
            CancellationToken ct) =>
        {
            await relay.StopAsync(sessionId);
            return Results.Ok(new { stopped = true, sessionId });
        });
    }
}
