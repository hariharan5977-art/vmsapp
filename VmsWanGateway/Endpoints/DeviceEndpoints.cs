using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Security.Claims;

namespace VmsWanGateway.Endpoints;

public static class DeviceEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/device").RequireAuthorization();

        // GET /wan/device/list
        group.MapGet("/list", async (ClaimsPrincipal user, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var path = string.IsNullOrEmpty(userId) ? "/api/device/list" : $"/api/device/list?ownerId={userId}";
            var resp = await bridge.ProxyGetAsync(path, ct);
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

        // POST /wan/device/add  [Admin only]
        group.MapPost("/add", async ([FromBody] JsonNode body, TvtBridgeClient bridge, HttpContext httpContext, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync("/api/device/add", JsonContent.Create(body), ct);
            httpContext.Response.StatusCode = (int)resp.StatusCode;
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        }).RequireAuthorization("AdminOnly");

        // POST /wan/device/add-nat  [Admin only] — Verify & add P2P/NAT device by serial number
        group.MapPost("/add-nat", async ([FromBody] JsonNode body, TvtBridgeClient bridge, HttpContext httpContext, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync("/api/device/add-nat", JsonContent.Create(body), ct);
            httpContext.Response.StatusCode = (int)resp.StatusCode;
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        }).RequireAuthorization("AdminOnly");

        // PUT /wan/device/{deviceId}  [Admin only]
        group.MapPut("/{deviceId}", async (string deviceId, [FromBody] JsonNode body, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPutAsync($"/api/device/{deviceId}", JsonContent.Create(body), ct);
            return Results.StatusCode((int)resp.StatusCode);
        }).RequireAuthorization("AdminOnly");

        // DELETE /wan/device/{deviceId}  [Admin only]
        group.MapDelete("/{deviceId}", async (string deviceId, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyDeleteAsync($"/api/device/{deviceId}", ct);
            return Results.StatusCode((int)resp.StatusCode);
        }).RequireAuthorization("AdminOnly");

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
