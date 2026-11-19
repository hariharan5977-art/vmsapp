using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Avalonia.Services;

namespace Vms.Desktop.Avalonia.ViewModels
{
    public partial class MainViewModel : ViewModelBase
    {
        private readonly WanApiService _api;

        [ObservableProperty]
        private bool _isLoggedIn = false;

        [ObservableProperty]
        private string _activeSection = "Live";

        [ObservableProperty]
        private object? _currentView;

        public LoginViewModel LoginVM { get; }
        public LiveViewModel LiveVM { get; }
        public PlaybackViewModel PlaybackVM { get; }
        public DevicesViewModel DevicesVM { get; }
        public SettingsViewModel SettingsVM { get; }

        public MainViewModel()
        {
            _api = new WanApiService();

            LoginVM = new LoginViewModel(_api, OnLoginSuccess);
            LiveVM = new LiveViewModel(_api);
            PlaybackVM = new PlaybackViewModel(_api);
            DevicesVM = new DevicesViewModel(_api);
            SettingsVM = new SettingsViewModel(_api);

            CurrentView = LoginVM;
        }

        private void OnLoginSuccess()
        {
            IsLoggedIn = true;
            Navigate("Live");
        }

        [RelayCommand]
        public void Navigate(string section)
        {
            ActiveSection = section;
            CurrentView = section switch
            {
                "Live" => LiveVM,
                "Playback" => PlaybackVM,
                "Devices" => DevicesVM,
                "Settings" => SettingsVM,
                _ => LiveVM
            };
        }

        [RelayCommand]
        public void Logout()
        {
            IsLoggedIn = false;
            CurrentView = LoginVM;
        }
    }
}
