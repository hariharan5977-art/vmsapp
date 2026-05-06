using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Endpoints;

public record PtzRequest(string DeviceId, int ChannelId, string Command, int Speed, string Action);
public record PresetRequest(string DeviceId, int ChannelId, int PresetId);

public static class PtzEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/ptz").RequireAuthorization();

        // POST /wan/ptz/control  { deviceId, channelId, command, speed, action }
        group.MapPost("/control", async (
            [FromBody] PtzRequest req,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/ptz/control", JsonContent.Create(req), ct);
            return Results.StatusCode((int)resp.StatusCode);
        });

        // POST /wan/ptz/preset/goto
        group.MapPost("/preset/goto", async (
            [FromBody] PresetRequest req,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/ptz/preset/goto", JsonContent.Create(req), ct);
            return Results.StatusCode((int)resp.StatusCode);
        });

        // POST /wan/ptz/preset/set
        group.MapPost("/preset/set", async (
            [FromBody] PresetRequest req,
            TvtBridgeClient bridge,
            CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/ptz/preset/set", JsonContent.Create(req), ct);
            return Results.StatusCode((int)resp.StatusCode);
        });
    }
}
