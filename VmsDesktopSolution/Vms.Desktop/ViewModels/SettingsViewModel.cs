using System;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Services;

namespace Vms.Desktop.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;

        [ObservableProperty]
        private string _theme = "Dark";

        partial void OnThemeChanged(string value)
        {
            Vms.Desktop.Entry.App.ApplyTheme(value);
        }

        [ObservableProperty]
        private bool _autoStartFirstDevice = true;

        [ObservableProperty]
        private bool _enableAudioNotifications = true;

        [ObservableProperty]
        private int _maxNotificationCount = 10;

        [ObservableProperty]
        private int _logFileSizeLimitMb = 10;

        [ObservableProperty]
        private int _defaultNvrPort = 6036;

        [ObservableProperty]
        private int _nvrSyncIntervalSeconds = 60;

        [ObservableProperty]
        private bool _backgroundWarmupDevices = true;

        [ObservableProperty]
        private int _maxConcurrentWarmups = 4;

        [ObservableProperty]
        private bool _autoSyncOnStartup = true;

        public SettingsViewModel()
        {
            _settingsService = SettingsService.Instance;
            LoadSettings();
        }

        public void LoadSettings()
        {
            var current = _settingsService.Current;
            Theme = current.Theme ?? "Dark";
            AutoStartFirstDevice = current.AutoStartFirstDevice;
            EnableAudioNotifications = current.EnableAudioNotifications;
            MaxNotificationCount = current.MaxNotificationCount;
            LogFileSizeLimitMb = current.LogFileSizeLimitMb;

            DefaultNvrPort = current.DefaultNvrPort;
            NvrSyncIntervalSeconds = current.NvrSyncIntervalSeconds;
            BackgroundWarmupDevices = current.BackgroundWarmupDevices;
            MaxConcurrentWarmups = current.MaxConcurrentWarmups;
            AutoSyncOnStartup = current.AutoSyncOnStartup;
        }

        [RelayCommand]
        private void Save()
        {
            var current = _settingsService.Current;
            current.Theme = Theme;
            current.AutoStartFirstDevice = AutoStartFirstDevice;
            current.EnableAudioNotifications = EnableAudioNotifications;
            current.MaxNotificationCount = MaxNotificationCount;
            current.LogFileSizeLimitMb = LogFileSizeLimitMb;

            current.DefaultNvrPort = DefaultNvrPort;
            current.NvrSyncIntervalSeconds = NvrSyncIntervalSeconds;
            current.BackgroundWarmupDevices = BackgroundWarmupDevices;
            current.MaxConcurrentWarmups = MaxConcurrentWarmups;
            current.AutoSyncOnStartup = AutoSyncOnStartup;

            _settingsService.Save();

            // Apply theme dynamically
            Vms.Desktop.Entry.App.ApplyTheme(Theme);

            MessageBox.Show("Configuration updated and saved successfully.", "Settings Saved", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
