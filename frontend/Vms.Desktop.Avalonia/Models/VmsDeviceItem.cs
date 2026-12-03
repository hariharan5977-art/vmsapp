using CommunityToolkit.Mvvm.ComponentModel;

namespace Vms.Desktop.Avalonia.Models
{
    public class VmsDeviceItem : ObservableObject
    {
        public string Name { get; set; } = "";
        public string IpOrCloudId { get; set; } = "";
        public string Status { get; set; } = "Online";
        public int ChannelCount { get; set; } = 8;
        public string Type { get; set; } = "NVR";
    }
}
