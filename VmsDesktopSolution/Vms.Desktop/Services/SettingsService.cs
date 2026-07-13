using System;
using System.IO;
using System.Text.Json;

namespace Vms.Desktop.Services
{
    public class UserSettings
    {
        public string LastUsername { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
        public string LastServer { get; set; } = "vms-alb-106034903.ap-south-1.elb.amazonaws.com";

        // Application Settings
        public string Theme { get; set; } = "Dark";
        public bool AutoStartFirstDevice { get; set; } = true;
        public bool EnableAudioNotifications { get; set; } = true;
        public int MaxNotificationCount { get; set; } = 10;
        public int LogFileSizeLimitMb { get; set; } = 10;

        // NVR Settings
        public int DefaultNvrPort { get; set; } = 6036;
        public int NvrSyncIntervalSeconds { get; set; } = 60;
        public bool BackgroundWarmupDevices { get; set; } = true;
        public int MaxConcurrentWarmups { get; set; } = 4;
        public bool AutoSyncOnStartup { get; set; } = true;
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
                var json = JsonSerializer.Serialize(_current);
                File.WriteAllText(_filePath, json);
            }
            catch { /* Log error in production */ }
        }

        private UserSettings Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    var settings = JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
                    if (settings.LastServer.Contains("2142702206") || settings.LastServer.Contains("399454068") || settings.LastServer == "vms.coloron.com" || settings.LastServer == "13.201.102.21" || settings.LastServer == "localhost" || settings.LastServer == "127.0.0.1" || string.IsNullOrEmpty(settings.LastServer))
                    {
                        settings.LastServer = "vms-alb-106034903.ap-south-1.elb.amazonaws.com";
                    }
                    return settings;
                }
            }
            catch { /* Fallback to new settings */ }
            return new UserSettings();
        }
    }
}
