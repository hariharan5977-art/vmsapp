using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VmsWanGateway.Adapters;
using VmsWanGateway.Auth;
using VmsWanGateway.Models;

namespace VmsWanGateway.Controllers;

[ApiController]
[Route("wan/auth")]
public class WanAuthController : ControllerBase
{
    private readonly IJwtService _jwt;
    private readonly JwtConfig _config;
    private readonly TvtBridgeClient _bridge;
    private readonly ILogger<WanAuthController> _logger;

    public WanAuthController(
        IJwtService jwt,
        JwtConfig config,
        TvtBridgeClient bridge,
        ILogger<WanAuthController> logger)
    {
        _jwt = jwt;
        _config = config;
        _bridge = bridge;
        _logger = logger;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var result = await _bridge.PostAsync<BridgeApiResponse>("/api/user/login", req, ct);

        if (result == null || !result.Success || result.Data == null)
        {
            _logger.LogWarning("[WAN-Auth] Login failed for user: {Username}", req.Username);
            return Unauthorized();
        }

        var accessToken = _jwt.GenerateAccessToken(
            result.Data.Id,
            new[] { result.Data.Role ?? "user" },
            Array.Empty<string>());

        var refreshToken = _jwt.GenerateRefreshToken();
        RefreshTokenStore.Store(refreshToken, result.Data.Id, _config.RefreshTokenDays);

        _logger.LogInformation("[WAN-Auth] Login OK userId={UserId}", result.Data.Id);

        return Ok(new
        {
            accessToken,
            refreshToken,
            expiresIn = _config.AccessTokenMinutes * 60,
            tokenType = "Bearer"
        });
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
    {
        var (valid, userId) = RefreshTokenStore.Validate(req.RefreshToken);
        if (!valid) return Unauthorized();

        var user = await _bridge.GetAsync<BridgeSavedUser>($"/api/user/{userId}", ct);
        string role = user?.Role ?? "user";

        RefreshTokenStore.Revoke(req.RefreshToken);
        var newAccess = _jwt.GenerateAccessToken(userId, new[] { role }, Array.Empty<string>());
        var newRefresh = _jwt.GenerateRefreshToken();
        RefreshTokenStore.Store(newRefresh, userId, _config.RefreshTokenDays);

        return Ok(new { accessToken = newAccess, refreshToken = newRefresh });
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout([FromBody] RefreshRequest req)
    {
        RefreshTokenStore.Revoke(req.RefreshToken);
        return Ok(new { message = "Logged out" });
    }
}
