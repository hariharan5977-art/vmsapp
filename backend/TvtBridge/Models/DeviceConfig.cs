using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace TvtBridge.Models
{
    [BsonIgnoreExtraElements]
    public class SavedDevice
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [JsonPropertyName("id")]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("name")]
        [JsonPropertyName("name")]
        public string Name { get; set; } = "New Device";

        [BsonElement("ipAddress")]
        [JsonPropertyName("ipAddress")]
        public string IpAddress { get; set; } = "";

        [BsonElement("cloudId")]
        [JsonPropertyName("cloudId")]
        public string? CloudId { get; set; } = "";

        /// <summary>
        /// Public/WAN IP address for remote access when local IP is unreachable.
        /// Use this with port forwarding on the NVR router (forward port 6036).
        /// </summary>
        [BsonElement("remoteIpAddress")]
        [JsonPropertyName("remoteIpAddress")]
        public string? RemoteIpAddress { get; set; } = "";

        [BsonElement("port")]
        [JsonPropertyName("port")]
        public int Port { get; set; } = 8000;

        [BsonElement("username")]
        [JsonPropertyName("username")]
        public string Username { get; set; } = "admin";

        [BsonElement("password")]
        [JsonPropertyName("password")]
        public string Password { get; set; } = "123456";

        [BsonElement("deviceType")]
        [JsonPropertyName("type")]
        public string Type { get; set; } = "nvr";

        [BsonElement("channelCount")]
        [JsonPropertyName("channels")]
        public int Channels { get; set; } = 0;

        [BsonElement("userId")]
        [JsonPropertyName("userId")]
        public string? OwnerId { get; set; } = "69020ca5e480f349e9c13b3f";

        [BsonElement("createdAt")]
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("connectionType")]
        [JsonPropertyName("connectionType")]
        public string ConnectionType { get; set; } = "LAN"; // LAN, WAN_NAT, WAN_DIRECT

        [BsonElement("connectionMode")]
        [JsonPropertyName("connectionMode")]
        public string ConnectionMode { get; set; } = "lan"; // lan, p2p

        [BsonElement("encryptedPassword")]
        [JsonPropertyName("encryptedPassword")]
        public string? EncryptedPassword { get; set; }

        [BsonElement("capabilities")]
        [JsonPropertyName("capabilities")]
        public Dictionary<string, bool> Capabilities { get; set; } = new();

        [BsonElement("lastLoginMode")]
        [JsonPropertyName("lastLoginMode")]
        public string? LastLoginMode { get; set; }

        [BsonElement("lastKnownLanIp")]
        [JsonPropertyName("lastKnownLanIp")]
        public string? LastKnownLanIp { get; set; }

        [BsonElement("natStatus")]
        [JsonPropertyName("natStatus")]
        public string NatStatus { get; set; } = "Unknown";

        [BsonElement("rtspPath")]
        [JsonPropertyName("rtspPath")]
        public string RtspPath { get; set; } = "";

        [BsonElement("model")]
        [JsonPropertyName("model")]
        public string Model { get; set; } = "Unknown";

        [BsonElement("firmware")]
        [JsonPropertyName("firmware")]
        public string Firmware { get; set; } = "1.0.0";

        [BsonElement("status")]
        [JsonPropertyName("status")]
        public string Status { get; set; } = "offline";

        [BsonElement("channelsList")]
        [JsonPropertyName("channelsList")]
        public List<ChannelInfo>? ChannelsList { get; set; } = new();

        [BsonElement("whitelistedChannelIndices")]
        [JsonPropertyName("whitelistedChannelIndices")]
        public List<int> WhitelistedChannelIndices { get; set; } = new();

        [BsonElement("storage")]
        [JsonPropertyName("storage")]
        public StorageInfo? Storage { get; set; }
    }
}
