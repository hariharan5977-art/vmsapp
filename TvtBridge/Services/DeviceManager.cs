using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TvtBridge.Models;

namespace TvtBridge.Services
{
    public interface IDeviceManager
    {
        List<SavedDevice> GetAll(string? ownerId = null);
        SavedDevice? GetById(string id);
        void Add(SavedDevice device);
        void Remove(string id);
        void Update(string id, SavedDevice device);
        void UpdateStatus(string id, string status);
    }

    public class DeviceManager : IDeviceManager
    {
        private List<SavedDevice> _devices = new();
        private readonly string _filePath;

        public DeviceManager()
        {
            _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "devices.json");
            Load();
        }

        public List<SavedDevice> GetAll(string? ownerId = null)
        {
            if (string.IsNullOrEmpty(ownerId) || ownerId == "all")
                return _devices.ToList();
            
            return _devices.Where(d => d.OwnerId == ownerId).ToList();
        }

        public SavedDevice? GetById(string id)
        {
            return _devices.FirstOrDefault(d => d != null && d.Id == id);
        }

        public void Add(SavedDevice device)
        {
            if (device == null) return;
            if (string.IsNullOrEmpty(device.Id))
                device.Id = Guid.NewGuid().ToString();
            
            _devices.RemoveAll(d => d == null || d.Id == device.Id);
            _devices.Add(device);
            Save();
        }
        
        public void Remove(string id)
        {
            _devices.RemoveAll(d => d == null || d.Id == id);
            Save();
        }
        
        public void Update(string id, SavedDevice device)
        {
            if (device == null) return;
            var idx = _devices.FindIndex(d => d != null && d.Id == id);
            if(idx != -1)
            {
               _devices[idx] = device;
               Save();
            }
        }

        public void UpdateStatus(string id, string status)
        {
            var dev = _devices.FirstOrDefault(d => d != null && d.Id == id);
            if (dev != null)
            {
                dev.Status = status;
                Save();
            }
        }

        private void Load()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath);
                    var raw = JsonSerializer.Deserialize<List<SavedDevice>>(json);
                    if (raw != null)
                    {
                        // Clean up: remove nulls and keep only latest for each ID
                        _devices = raw
                            .Where(d => d != null && !string.IsNullOrEmpty(d.Id))
                            .GroupBy(d => d.Id)
                            .Select(g => g.Last())
                            .ToList();
                        
                        // Save the cleaned version immediately if it changed
                        if (raw.Count != _devices.Count) Save();
                    }
                }
                catch { }
            }
        }

        private void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(_devices, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
                Console.WriteLine($"[DevMgr] Successfully saved {_devices.Count} devices to {_filePath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[DevMgr] FAILED to save to {_filePath}: {ex.Message}");
            }
        }
    }
}
