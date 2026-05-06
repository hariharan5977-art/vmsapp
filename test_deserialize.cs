using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

public class Program 
{
    public static void Main() 
    {
        try 
        {
            var jsonBytes = File.ReadAllBytes(@"d:\project - Copy\api_out.json");
            var jsonString = System.Text.Encoding.Unicode.GetString(jsonBytes);
            // Quick cleanup of potential BOMs
            jsonString = jsonString.Trim().Trim('\uFEFF', '\u200B');

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var bridgeDevices = JsonSerializer.Deserialize<List<Vms.Desktop.ViewModels.BridgeDeviceStatusDto>>(jsonString, options);
            Console.WriteLine($"Successfully deserialized {bridgeDevices?.Count} devices.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR: {ex.Message}");
            Console.WriteLine(ex.ToString());
        }
    }
}

namespace Vms.Desktop.ViewModels
{
    public class BridgeDeviceStatusDto
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("ipAddress")]
        public string IpAddress { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("cloudId")]
        public string CloudId { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("port")]
        public int Port { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("channels")]
        public int Channels { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? OwnerId { get; set; }
    }
}
