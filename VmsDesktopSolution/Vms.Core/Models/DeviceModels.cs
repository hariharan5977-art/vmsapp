using System.Collections.Generic;

namespace Vms.Core.Models
{
    public class DeviceInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 80;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Type { get; set; } = "nvr"; // "nvr" or "camera"
        public int ChannelCount { get; set; }
        public string Status { get; set; } = "offline";
        public string CloudId { get; set; } = string.Empty; // P2P Serial Number
        
        // SDK Handle or Session ID
        public int SdkSessionId { get; set; } = -1;

        public List<ChannelInfo> Channels { get; set; } = new();

        public StorageInfo? Storage { get; set; }

        public object? Tag { get; set; }
    }

    public class ChannelInfo
    {
        private int _channelIndex;

        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("deviceId")]
        public string DeviceId { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        
        [System.Text.Json.Serialization.JsonPropertyName("channelId")]
        public int ChannelId 
        { 
            get => _channelIndex; 
            set => _channelIndex = value; 
        }

        [System.Text.Json.Serialization.JsonPropertyName("channelIndex")]
        public int ChannelIndex 
        { 
            get => _channelIndex; 
            set => _channelIndex = value; 
        }
        
        [System.Text.Json.Serialization.JsonPropertyName("isOnline")]
        public bool IsOnline { get; set; } = true;

        [System.Text.Json.Serialization.JsonPropertyName("online")]
        public bool Online 
        { 
            get => IsOnline; 
            set => IsOnline = value; 
        }
    }
    
    public enum StreamType
    {
        Main = 0,
        Sub = 1,
        Third = 2
    }
    public class AlarmInfo
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString();
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public int Channel { get; set; }
        public string ChannelName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public System.DateTime Timestamp { get; set; } = System.DateTime.Now;
        public string AlarmType { get; set; } = string.Empty;
    }

    public class StorageInfo
    {
        [System.Text.Json.Serialization.JsonPropertyName("totalCapacityBytes")]
        public long TotalCapacityBytes { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("freeSpaceBytes")]
        public long FreeSpaceBytes { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("diskCount")]
        public int DiskCount { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "Normal";

        [System.Text.Json.Serialization.JsonIgnore]
        public double UsedPercentage => TotalCapacityBytes > 0 ? (1.0 - (double)FreeSpaceBytes / TotalCapacityBytes) * 100.0 : 0;
    }

    public class RecordFile
    {
        public System.DateTime StartTime { get; set; }
        public System.DateTime EndTime { get; set; }
        public int Channel { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public uint RecordType { get; set; } = 2; // Default to Schedule (DD_RECORD_TYPE_SCHEDULE = 2)
    }
}
