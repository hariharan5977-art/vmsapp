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

        // GET /wan/playback/search
        group.MapGet("/search", async (
            [FromQuery] string sessionId,
            [FromQuery] int channelId,
            [FromQuery] string startTime,
            [FromQuery] string endTime,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var url = $"/api/playback/search?sessionId={Uri.EscapeDataString(sessionId)}&channelId={channelId}&startTime={Uri.EscapeDataString(startTime)}&endTime={Uri.EscapeDataString(endTime)}";
            var resp = await bridge.ProxyGetAsync(url, ct);
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        });

        var startHandler = async (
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
        };

        // POST /wan/playback/start
        group.MapPost("/start", startHandler);

        // POST /wan/stream/playback/start (client remote mode start)
        app.MapPost("/wan/stream/playback/start", startHandler).RequireAuthorization();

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

        // POST /wan/playback/download-start
        group.MapPost("/download-start", async (
            [FromBody] object req,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/playback/download-start", JsonContent.Create(req), ct);
            var content = await resp.Content.ReadAsStringAsync(ct);
            return Results.Content(content, "application/json", statusCode: (int)resp.StatusCode);
        });

        // GET /wan/playback/download-status/{jobId}
        group.MapGet("/download-status/{jobId}", async (
            string jobId,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyGetAsync($"/api/playback/download-status/{jobId}", ct);
            var content = await resp.Content.ReadAsStringAsync(ct);
            return Results.Content(content, "application/json", statusCode: (int)resp.StatusCode);
        });

        // GET /wan/playback/download-file/{jobId}
        group.MapGet("/download-file/{jobId}", async (
            string jobId,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyGetAsync($"/api/playback/download-file/{jobId}", ct);
            if (!resp.IsSuccessStatusCode)
            {
                return Results.StatusCode((int)resp.StatusCode);
            }
            var stream = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(stream, "video/mp4", fileDownloadName: $"clip_{jobId}.mp4");
        });
    }
}
