namespace VmsWanGateway.Models;

public record LoginRequest(string Username, string Password);
public record RefreshRequest(string RefreshToken);
public record BridgeSavedUser(string Id, string Username, string DisplayName, string Role);
public record BridgeApiResponse(bool Success, string Message, BridgeSavedUser? Data, string? ErrorCode);
public record AuthSuccessResponse(string AccessToken, string RefreshToken, int ExpiresIn, string TokenType = "Bearer");
