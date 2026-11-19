using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Avalonia.Services;

namespace Vms.Desktop.Avalonia.ViewModels
{
    public class VmsDeviceItem : ObservableObject
    {
        public string Name { get; set; } = "";
        public string IpOrCloudId { get; set; } = "";
        public string Status { get; set; } = "Online";
        public int ChannelCount { get; set; } = 8;
        public string Type { get; set; } = "NVR";
    }

    public partial class DevicesViewModel : ViewModelBase
    {
        private readonly WanApiService _api;

        [ObservableProperty]
        private ObservableCollection<VmsDeviceItem> _devices = new();

        [ObservableProperty]
        private VmsDeviceItem? _selectedDevice;

        [ObservableProperty]
        private string _statusText = "Loaded configured devices";

        public DevicesViewModel(WanApiService api)
        {
            _api = api;
            LoadMockDevices();
        }

        private void LoadMockDevices()
        {
            Devices.Add(new VmsDeviceItem { Name = "Main Entrance NVR", IpOrCloudId = "192.168.1.100", ChannelCount = 16, Status = "Online", Type = "TVT 16CH NVR" });
            Devices.Add(new VmsDeviceItem { Name = "Warehouse DVR", IpOrCloudId = "192.168.1.101", ChannelCount = 8, Status = "Online", Type = "TVT 8CH DVR" });
            Devices.Add(new VmsDeviceItem { Name = "Remote Branch P2P", IpOrCloudId = "NVSEE-782190", ChannelCount = 4, Status = "Online", Type = "P2P Cloud Device" });
        }

        [RelayCommand]
        public async Task RefreshDevicesAsync()
        {
            StatusText = "Synchronizing devices with VmsWanGateway...";
            await Task.Delay(400);
            StatusText = $"Total Active Devices: {Devices.Count}";
        }
    }
}
