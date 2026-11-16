using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace VmsWanGateway.Endpoints;

public static class UserEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/user").RequireAuthorization();

        // POST /wan/user/register  [Admin only] — Create a new user account
        group.MapPost("/register", async ([FromBody] JsonNode body, TvtBridgeClient bridge, HttpContext httpContext, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync("/api/user/register", JsonContent.Create(body), ct);
            httpContext.Response.StatusCode = (int)resp.StatusCode;
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        }).RequireAuthorization("AdminOnly");

        // GET /wan/user/list  [Admin only]
        group.MapGet("/list", async (TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyGetAsync("/api/user/list", ct);
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        }).RequireAuthorization("AdminOnly");

        // PUT /wan/user/{id}  [Admin only] — Update user details / role / permissions
        group.MapPut("/{id}", async (string id, [FromBody] JsonNode body, TvtBridgeClient bridge, HttpContext httpContext, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPutAsync($"/api/user/{id}", JsonContent.Create(body), ct);
            httpContext.Response.StatusCode = (int)resp.StatusCode;
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        }).RequireAuthorization("AdminOnly");

        // POST /wan/user/{id}/devices  [Admin only] — Assign devices to user
        group.MapPost("/{id}/devices", async (string id, [FromBody] JsonNode body, TvtBridgeClient bridge, HttpContext httpContext, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyPostAsync($"/api/user/{id}/devices", JsonContent.Create(body), ct);
            httpContext.Response.StatusCode = (int)resp.StatusCode;
            var content = await resp.Content.ReadAsStreamAsync(ct);
            return Results.Stream(content, "application/json");
        }).RequireAuthorization("AdminOnly");

        // DELETE /wan/user/{id}  [Admin only]
        group.MapDelete("/{id}", async (string id, TvtBridgeClient bridge, CancellationToken ct) =>
        {
            var resp = await bridge.ProxyDeleteAsync($"/api/user/{id}", ct);
            return Results.StatusCode((int)resp.StatusCode);
        }).RequireAuthorization("AdminOnly");
    }
}
