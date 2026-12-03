using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TvtBridge.Models
{
    /// <summary>
    /// Disk/storage information
    /// </summary>
    public class DiskInfo
    {
        public int DiskId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = "HDD"; // Added Type
        public long TotalBytes { get; set; }
        public long UsedBytes { get; set; }
        public long FreeBytes { get; set; }
        public double UsagePercent => TotalBytes > 0 ? (UsedBytes * 100.0 / TotalBytes) : 0;
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Storage information for device
    /// </summary>
    public class StorageInfo
    {
        [System.Text.Json.Serialization.JsonPropertyName("totalDisks")]
        public int TotalDisks { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("diskCount")]
        public int DiskCount { get; set; } 
        
        [System.Text.Json.Serialization.JsonPropertyName("totalCapacityBytes")]
        public long TotalCapacityBytes { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("usedCapacityBytes")]
        public long UsedCapacityBytes { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("freeCapacityBytes")]
        public long FreeCapacityBytes { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("freeSpaceBytes")]
        public long FreeSpaceBytes { get; set; } 
        
        [System.Text.Json.Serialization.JsonIgnore]
        public double UsagePercent => TotalCapacityBytes > 0 ? (UsedCapacityBytes * 100.0 / TotalCapacityBytes) : 0;

        [System.Text.Json.Serialization.JsonPropertyName("disks")]
        public List<DiskInfo> Disks { get; set; } = new();

        public void CalculateTotals()
        {
            TotalDisks = Disks.Count;
            DiskCount = Disks.Count;
            TotalCapacityBytes = Disks.Sum(d => d.TotalBytes);
            FreeCapacityBytes = Disks.Sum(d => d.FreeBytes);
            FreeSpaceBytes = FreeCapacityBytes;
            UsedCapacityBytes = TotalCapacityBytes - FreeCapacityBytes;
        }
    }

    /// <summary>
    /// Device login request
    /// </summary>
    public class DeviceLoginRequest
    {
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 8000;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int ConnectTimeout { get; set; } = 5000; // milliseconds
        public string? CloudId { get; set; }
    }

    /// <summary>
    /// Device login response
    /// </summary>
    public class DeviceLoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? SessionId { get; set; }
        public DeviceInfo? Device { get; set; }
    }

    /// <summary>
    /// Device information
    /// </summary>
    public class DeviceInfo
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string FirmwareVersion { get; set; } = string.Empty;
        public int ChannelCount { get; set; }
        public List<ChannelInfo> Channels { get; set; } = new();
        public StorageInfo? Storage { get; set; }
    }

    /// <summary>
    /// Channel/camera information
    /// </summary>
    public class ChannelInfo
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("deviceId")]
        public string DeviceId { get; set; } = string.Empty;

        [JsonPropertyName("channelId")]
        public int ChannelId { get; set; }

        [JsonPropertyName("channelIndex")]
        public int ChannelIndex { get; set; } // Desktop compatibility

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("online")]
        public bool Online { get; set; }

        [JsonPropertyName("isOnline")]
        public bool IsOnline { get; set; } = true;

        [JsonPropertyName("channelName")]
        public string ChannelName 
        { 
            get => Name; 
            set => Name = value; 
        }

        public string CameraType { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;
        public int Framerate { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Protocol { get; set; } = string.Empty;
        public string? RtspUrl { get; set; }
    }

    /// <summary>
    /// Stream URL response
    /// </summary>
    public class StreamUrlResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? RtspUrl { get; set; }
        public string? HlsUrl { get; set; }
        public StreamType StreamType { get; set; }
        public int ChannelId { get; set; }
    }

    public enum StreamType
    {
        Main,
        Sub,
        ThirdStream
    }

    /// <summary>
    /// PTZ control request
    /// </summary>
    public class PtzControlRequest
    {
        public string? DeviceId { get; set; }
        public int ChannelId { get; set; }
        public string? Command { get; set; }
        public int Speed { get; set; } = 5; // 1-7
        public int Duration { get; set; } = 500; // milliseconds for continuous commands
        public string? Action { get; set; }
    }

    public enum PtzCommand
    {
        Up,
        Down,
        Left,
        Right,
        ZoomIn,
        ZoomOut,
        FocusNear,
        FocusFar,
        IrisOpen,
        IrisClose,
        PresetGoto,
        PresetSet,
        PresetDelete,
        Stop
    }

    /// <summary>
    /// Recording search request
    /// </summary>
    public class RecordingSearchRequest
    {
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public RecordingType RecordingType { get; set; } = RecordingType.All;
    }

    public enum RecordingType
    {
        All,
        Motion,
        Alarm,
        Manual,
        Schedule
    }

    /// <summary>
    /// Recording file info
    /// </summary>
    public class RecordingFileInfo
    {
        public string FileId { get; set; } = string.Empty;
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public long FileSizeBytes { get; set; }
        public RecordingType RecordingType { get; set; }
    }

    /// <summary>
    /// Playback request
    /// </summary>
    public class PlaybackRequest
    {
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Speed { get; set; } = 1; // 1=normal, 2=2x, etc.
    }

    /// <summary>
    /// Playback URL response
    /// </summary>
    public class PlaybackUrlResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? PlaybackUrl { get; set; }
        public int ChannelId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    /// <summary>
    /// API response envelope
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public string? ErrorCode { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Success")
            => new() { Success = true, Data = data, Message = message };

        public static ApiResponse<T> Error(string message, string? errorCode = null)
            => new() { Success = false, Message = message, ErrorCode = errorCode };
    }
}
