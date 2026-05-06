using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Endpoints;

public static class DeviceEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/device").RequireAuthorization();

        // GET /wan/device/list
        group.MapGet("/list", async (TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyGetAsync("/api/device/list", ct);
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        });

        // GET /wan/device/{deviceId}/channels
        group.MapGet("/{deviceId}/channels", async (string deviceId, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyGetAsync($"/api/device/{deviceId}/channels", ct);
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        });

        // GET /wan/device/{deviceId}/status
        group.MapGet("/{deviceId}/status", async (string deviceId, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyGetAsync($"/api/device/{deviceId}/status", ct);
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        });

        // POST /wan/device/{deviceId}/sync  [Admin only]
        group.MapPost("/{deviceId}/sync", async (string deviceId, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                $"/api/device/{deviceId}/sync",
                new StringContent("", System.Text.Encoding.UTF8, "application/json"), ct);
            return Results.StatusCode((int)resp.StatusCode);
        }).RequireAuthorization("AdminOnly");

        // POST /wan/device/reload  [Admin only]
        group.MapPost("/reload", async (TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync(
                "/api/device/reload",
                new StringContent("", System.Text.Encoding.UTF8, "application/json"), ct);
            return Results.StatusCode((int)resp.StatusCode);
        }).RequireAuthorization("AdminOnly");
    }
}
