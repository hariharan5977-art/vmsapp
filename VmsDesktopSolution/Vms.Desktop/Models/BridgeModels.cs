using System;
using System.Text.Json.Serialization;

namespace Vms.Desktop.Models
{
    public class SavedUser
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("username")]
        public string Username { get; set; } = "";

        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = "";

        [JsonPropertyName("role")]
        public string Role { get; set; } = "Viewer";

        [JsonPropertyName("password")]
        public string? Password { get; set; }

        [JsonPropertyName("assignedDeviceIds")]
        public System.Collections.Generic.List<string> AssignedDeviceIds { get; set; } = new();

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ApiResponse<T>
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; } = "";

        [JsonPropertyName("data")]
        public T? Data { get; set; }
    }

    public class BridgeDeviceDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("channels")]
        public int Channels { get; set; }

        [JsonPropertyName("channelsList")]
        public List<BridgeChannelDto>? ChannelsList { get; set; }

        [JsonPropertyName("ipAddress")]
        public string IpAddress { get; set; } = "";

        [JsonPropertyName("cloudId")]
        public string? CloudId { get; set; }

        [JsonPropertyName("port")]
        public int Port { get; set; }
    }

    public class BridgeChannelDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("channelIndex")]
        public int ChannelIndex { get; set; }

        [JsonPropertyName("isOnline")]
        public bool IsOnline { get; set; }
    }

    public class UpdateCheckResult
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("version")]
        public string Version { get; set; } = "";

        [JsonPropertyName("releaseNotes")]
        public string ReleaseNotes { get; set; } = "";

        [JsonPropertyName("downloadUrl")]
        public string DownloadUrl { get; set; } = "";
    }
}
