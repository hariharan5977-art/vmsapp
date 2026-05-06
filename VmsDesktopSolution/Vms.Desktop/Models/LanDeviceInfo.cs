namespace Vms.Desktop.Models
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
        public bool IsSaved { get; set; } = false;
        public string? SavedName { get; set; }

        // UI helper: shows the display name (saved name takes priority)
        public string DisplayName => !string.IsNullOrEmpty(SavedName) ? SavedName : DeviceName;
        // UI helper: status text
        public string Status => IsSaved ? "✓ Saved" : "Available";
    }
}
