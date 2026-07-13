using System;
using System.Text.Json;
using System.Net.Http.Json;

public record BridgeApiResponse(bool Success, string Message, BridgeSavedUser Data, string ErrorCode);
public record BridgeSavedUser(string Id, string Username, string DisplayName, string Role);

var json = "{\"success\":true,\"message\":\"Authenticated successfully\",\"data\":{\"id\":\"69020ca5e480f349e9c13b3f\",\"username\":\"admin\",\"password\":\"$2a$11$0Ff2W/E6V5A.F6fQ2iR3wOq1y11U1/N52Xy7xU62u.O8x8i8m0s\",\"displayName\":\"Administrator\",\"role\":\"Admin\",\"createdAt\":\"2026-06-25T06:14:52.417Z\",\"updatedAt\":\"2026-06-25T06:14:52.417Z\",\"userIp\":null},\"errorCode\":null}";
var res = JsonSerializer.Deserialize<BridgeApiResponse>(json);
Console.WriteLine($"Success: {res.Success}, Data: {(res.Data != null ? "Not Null" : "Null")}");
