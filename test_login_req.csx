using System;
using System.Text.Json;

public record LoginRequest(string Username, string Password);

var json = "{\"username\":\"admin\",\"password\":\"admin123\"}";
var req = JsonSerializer.Deserialize<LoginRequest>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));
Console.WriteLine($"Username: {req.Username}, Password: {req.Password}");
