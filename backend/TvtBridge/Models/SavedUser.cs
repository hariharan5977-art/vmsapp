using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;

namespace TvtBridge.Models
{
    [BsonIgnoreExtraElements]
    public class SavedUser
    {
        [BsonId]
        [JsonPropertyName("id")]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonElement("username")]
        [JsonPropertyName("username")]
        public string Username { get; set; } = "";

        [BsonElement("password")]
        [JsonPropertyName("password")]
        public string Password { get; set; } = "";

        [BsonElement("displayName")]
        [JsonPropertyName("displayName")]
        public string DisplayName { get; set; } = "";

        [BsonElement("role")]
        [JsonPropertyName("role")]
        public string Role { get; set; } = "Viewer";

        [BsonElement("createdAt")]
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("updatedAt")]
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [BsonElement("userip")]
        [JsonPropertyName("userIp")]
        public string? UserIp { get; set; }

        [BsonElement("assignedDeviceIds")]
        [JsonPropertyName("assignedDeviceIds")]
        public System.Collections.Generic.List<string> AssignedDeviceIds { get; set; } = new();
    }
}
