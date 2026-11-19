using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Avalonia.Services;

namespace Vms.Desktop.Avalonia.ViewModels
{
    public partial class SettingsViewModel : ViewModelBase
    {
        private readonly WanApiService _api;

        [ObservableProperty]
        private string _gatewayUrl = "https://vms-wan-gateway.onrender.com";

        [ObservableProperty]
        private bool _hardwareAcceleration = true;

        [ObservableProperty]
        private int _bufferMilliseconds = 250;

        [ObservableProperty]
        private string _theme = "Dark (Surveillance Optimized)";

        [ObservableProperty]
        private string _statusMessage = "All settings saved locally.";

        public SettingsViewModel(WanApiService api)
        {
            _api = api;
            _gatewayUrl = _api.BaseUrl;
        }

        [RelayCommand]
        public void SaveSettings()
        {
            _api.SetBaseUrl(GatewayUrl);
            StatusMessage = "Configuration saved successfully!";
        }
    }
}
