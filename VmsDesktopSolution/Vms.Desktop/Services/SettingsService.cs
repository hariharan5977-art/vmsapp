using System;
using System.IO;
using System.Text.Json;

namespace Vms.Desktop.Services
{
    public class UserSettings
    {
        public string LastUsername { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
        public string LastServer { get; set; } = "vms-wan-gateway.onrender.com";

        // Notification Settings
        public string Theme { get; set; } = "Dark";
        public bool AutoStartFirstDevice { get; set; } = true;
        public bool EnableAudioNotifications { get; set; } = true;
        public bool EnablePopupToasts { get; set; } = true;
        public bool PlaySoundOnMotion { get; set; } = true;
        public bool PlaySoundOnSensor { get; set; } = true;
        public bool PlaySoundOnVideoLoss { get; set; } = true;
        public int ToastDurationSeconds { get; set; } = 8;
        public int MaxNotificationCount { get; set; } = 10;
        public int LogFileSizeLimitMb { get; set; } = 10;

        // NVR & Network Settings
        public int DefaultNvrPort { get; set; } = 6036;
        public int NvrSyncIntervalSeconds { get; set; } = 60;
        public bool BackgroundWarmupDevices { get; set; } = true;
        public int MaxConcurrentWarmups { get; set; } = 4;
        public bool AutoSyncOnStartup { get; set; } = true;
        public bool AutoReconnectNvr { get; set; } = true;
        public int ReconnectRetryIntervalSeconds { get; set; } = 15;

        // Versioning
        public string AppVersion { get; set; } = "1.0.0";
    }

    public class SettingsService
    {
        private static SettingsService? _instance;
        public static SettingsService Instance => _instance ??= new SettingsService();

        private readonly string _filePath;
        private UserSettings _current;

        public SettingsService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dir = Path.Combine(appData, "VmsEnterprise");
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "user_settings.json");
            _current = Load();
        }

        public UserSettings Current => _current;

        public void Save()
        {
            try
            {
                var currentAssemblyVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.4.6";
                _current.AppVersion = currentAssemblyVersion;
                var json = JsonSerializer.Serialize(_current);
                File.WriteAllText(_filePath, json);
            }
            catch { /* Log error in production */ }
        }

        private UserSettings Load()
        {
            var currentAssemblyVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.4.6";
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    var settings = JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
                    if (settings.LastServer.Contains("2142702206") || settings.LastServer.Contains("399454068") || settings.LastServer == "vms.coloron.com" || settings.LastServer == "13.201.102.21" || settings.LastServer.Contains("amazonaws.com") || string.IsNullOrEmpty(settings.LastServer))
                    {
                        settings.LastServer = "vms-wan-gateway.onrender.com";
                    }
                    settings.AppVersion = currentAssemblyVersion;
                    return settings;
                }
            }
            catch { /* Fallback to new settings */ }
            var newSettings = new UserSettings();
            newSettings.AppVersion = currentAssemblyVersion;
            return newSettings;
        }
    }
}
