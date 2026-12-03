using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Text.Json.Serialization;

namespace Vms.Desktop.ViewModels
{
    public class BridgeDeviceStatusDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("ipAddress")]
        public string IpAddress { get; set; } = string.Empty;

        [JsonPropertyName("cloudId")]
        public string CloudId { get; set; } = string.Empty;

        [JsonPropertyName("port")]
        public int Port { get; set; }

        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;

        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;

        [JsonPropertyName("channels")]
        public int Channels { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("userId")]
        public string? OwnerId { get; set; }

        [JsonPropertyName("channelsList")]
        public List<Vms.Core.Models.ChannelInfo>? ChannelsList { get; set; }

        [JsonPropertyName("storage")]
        public Vms.Core.Models.StorageInfo? Storage { get; set; }

        [JsonPropertyName("whitelistedChannelIndices")]
        public List<int>? WhitelistedChannelIndices { get; set; } = new();
    }
}
