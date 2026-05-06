using System;
using System.IO;
using System.Text.Json;

namespace Vms.Desktop.Services
{
    public class UserSettings
    {
        public string LastUsername { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
        public string LastServer { get; set; } = "localhost";
    }

    public class SettingsService
    {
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
                    return JsonSerializer.Deserialize<UserSettings>(json) ?? new UserSettings();
                }
            }
            catch { /* Fallback to new settings */ }
            return new UserSettings();
        }
    }
}
