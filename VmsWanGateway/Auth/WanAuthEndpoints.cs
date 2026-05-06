using System.Collections.Concurrent;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;

namespace VmsWanGateway.Auth;

/// <summary>
/// In-memory refresh token store.
/// For multi-instance production: replace with Redis or a DB-backed store.
/// </summary>
public static class RefreshTokenStore
{
    private static readonly ConcurrentDictionary<string, (string UserId, DateTime Expires)> _tokens = new();

    public static void Store(string token, string userId, int days)
        => _tokens[token] = (userId, DateTime.UtcNow.AddDays(days));

    public static (bool Valid, string UserId) Validate(string token)
    {
        if (_tokens.TryGetValue(token, out var t) && t.Expires > DateTime.UtcNow)
            return (true, t.UserId);
        return (false, "");
    }

    public static void Revoke(string token) => _tokens.TryRemove(token, out _);

    public static void Cleanup()
    {
        var expired = _tokens.Where(kv => kv.Value.Expires < DateTime.UtcNow)
                              .Select(kv => kv.Key).ToList();
        expired.ForEach(k => _tokens.TryRemove(k, out _));
    }
}

public static class WanAuthEndpoints
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/wan/auth");

        // POST /wan/auth/login
        group.MapPost("/login", async (
            [FromBody] LoginRequest req,
            IJwtService jwt,
            JwtConfig config,
            TvtBridgeClient bridge,
            ILogger<Program> logger,
            CancellationToken ct) =>
        {
            // Delegate authentication to the existing TvtBridge user API
            var result = await bridge.PostAsync<LoginResponse>(
                "/api/auth/login", req, ct);

            if (result == null || !result.Success)
            {
                logger.LogWarning("[WAN-Auth] Failed login attempt for user: {u}", req.Username);
                return Results.Unauthorized();
            }

            var accessToken = jwt.GenerateAccessToken(
                result.UserId!,
                result.Roles ?? new[] { "user" },
                result.DeviceIds ?? Array.Empty<string>());

            var refreshToken = jwt.GenerateRefreshToken();
            RefreshTokenStore.Store(refreshToken, result.UserId!, config.RefreshTokenDays);

            logger.LogInformation("[WAN-Auth] Login OK userId={uid}", result.UserId);

            return Results.Ok(new
            {
                accessToken,
                refreshToken,
                expiresIn = config.AccessTokenMinutes * 60,
                tokenType = "Bearer"
            });
        }).AllowAnonymous();

        // POST /wan/auth/refresh
        group.MapPost("/refresh", (
            [FromBody] RefreshRequest req,
            IJwtService jwt,
            JwtConfig config) =>
        {
            var (valid, userId) = RefreshTokenStore.Validate(req.RefreshToken);
            if (!valid) return Results.Unauthorized();

            // Rotate refresh token on every use
            RefreshTokenStore.Revoke(req.RefreshToken);
            var newAccess = jwt.GenerateAccessToken(userId, new[] { "user" }, Array.Empty<string>());
            var newRefresh = jwt.GenerateRefreshToken();
            RefreshTokenStore.Store(newRefresh, userId, config.RefreshTokenDays);

            return Results.Ok(new { accessToken = newAccess, refreshToken = newRefresh });
        }).AllowAnonymous();

        // POST /wan/auth/logout
        group.MapPost("/logout", (
            [FromBody] RefreshRequest req) =>
        {
            RefreshTokenStore.Revoke(req.RefreshToken);
            return Results.Ok(new { message = "Logged out" });
        }).RequireAuthorization();
    }
}

public record LoginRequest(string Username, string Password);
public record RefreshRequest(string RefreshToken);
public record LoginResponse(bool Success, string? UserId, string[]? Roles, string[]? DeviceIds);
