using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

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
        // Injects the authenticated user's ID as ownerId so devices are saved under the correct user.
        group.MapPost("/add", async (ClaimsPrincipal user, [FromBody] JsonNode body, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            // Ensure ownerId is set in the body before forwarding to the bridge
            if (body is JsonObject obj && !string.IsNullOrEmpty(userId))
            {
                obj["ownerId"] ??= JsonValue.Create(userId);
            }
            var resp = await bridge.ProxyPostAsync("/api/device/add", JsonContent.Create(body), ct);
            var raw = await resp.Content.ReadAsStringAsync(ct);
            return Results.Content(raw, "application/json", System.Text.Encoding.UTF8, (int)resp.StatusCode);
        }).RequireAuthorization("AdminOnly");

        // POST /wan/device/add-nat  [Admin only]
        // Add a P2P/NAT device by serial number. Injects the caller's userId as ownerId.
        group.MapPost("/add-nat", async (ClaimsPrincipal user, [FromBody] JsonNode body, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (body is JsonObject obj && !string.IsNullOrEmpty(userId))
            {
                obj["ownerId"] ??= JsonValue.Create(userId);
            }
            var resp = await bridge.ProxyPostAsync("/api/device/add-nat", JsonContent.Create(body), ct);
            var raw = await resp.Content.ReadAsStringAsync(ct);
            return Results.Content(raw, "application/json", System.Text.Encoding.UTF8, (int)resp.StatusCode);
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
