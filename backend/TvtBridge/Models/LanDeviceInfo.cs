namespace TvtBridge.Models
{
    public class LanDeviceInfo
    {
        public string IpAddress { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public int Port { get; set; } = 6036;
        public int HttpPort { get; set; } = 80;
        public string DeviceType { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public int ChannelCount { get; set; } = 0;

        // Set to true if this device is already saved in user's device list
        public bool IsSaved { get; set; } = false;
        // Saved device name if already added
        public string? SavedName { get; set; }
        
        public string? OwnerId { get; set; }
    }
}
