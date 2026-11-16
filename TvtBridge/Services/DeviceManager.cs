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

            // Ensure encrypted password is set if plain password is present
            if (!string.IsNullOrEmpty(device.Password) && device.Password != "********")
            {
                device.EncryptedPassword = DpapiHelper.Encrypt(device.Password);
            }
            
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
               // Preserve existing password if caller sent masked password
               if (device.Password == "********" || device.Password == "****")
               {
                   device.Password = _devices[idx].Password;
                   device.EncryptedPassword = _devices[idx].EncryptedPassword;
               }
               else if (!string.IsNullOrEmpty(device.Password))
               {
                   device.EncryptedPassword = DpapiHelper.Encrypt(device.Password);
               }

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

                        bool needsMigrationSave = false;

                        // Decrypt credentials into memory for SDK use; migrate legacy plaintext
                        foreach (var dev in _devices)
                        {
                            if (!string.IsNullOrEmpty(dev.EncryptedPassword))
                            {
                                string decrypted = DpapiHelper.Decrypt(dev.EncryptedPassword);
                                if (!string.IsNullOrEmpty(decrypted))
                                {
                                    dev.Password = decrypted;
                                }
                            }
                            else if (!string.IsNullOrEmpty(dev.Password) && dev.Password != "********")
                            {
                                // Legacy cleartext entry detected: encrypt for next disk write
                                dev.EncryptedPassword = DpapiHelper.Encrypt(dev.Password);
                                needsMigrationSave = true;
                            }
                        }
                        
                        // Save the cleaned/migrated version immediately if it changed
                        if (raw.Count != _devices.Count || needsMigrationSave)
                        {
                            Save();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[DevMgr] Load failed from {_filePath}: {ex.Message}");
                }
            }
        }

        private void Save()
        {
            try
            {
                // Prepare disk representation where plaintext passwords are masked and DPAPI encryptedPassword is stored
                var diskList = _devices.Select(d => new SavedDevice
                {
                    Id = d.Id,
                    Name = d.Name,
                    IpAddress = d.IpAddress,
                    CloudId = d.CloudId,
                    RemoteIpAddress = d.RemoteIpAddress,
                    Port = d.Port,
                    Username = d.Username,
                    Password = "********", // Masked on disk to eliminate cleartext credential leakage
                    EncryptedPassword = !string.IsNullOrEmpty(d.Password) && d.Password != "********"
                        ? DpapiHelper.Encrypt(d.Password)
                        : d.EncryptedPassword,
                    Type = d.Type,
                    Channels = d.Channels,
                    OwnerId = d.OwnerId,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt,
                    ConnectionType = d.ConnectionType,
                    ConnectionMode = d.ConnectionMode,
                    Capabilities = d.Capabilities,
                    LastLoginMode = d.LastLoginMode,
                    LastKnownLanIp = d.LastKnownLanIp,
                    NatStatus = d.NatStatus,
                    RtspPath = d.RtspPath,
                    Model = d.Model,
                    Firmware = d.Firmware,
                    Status = d.Status,
                    ChannelsList = d.ChannelsList,
                    WhitelistedChannelIndices = d.WhitelistedChannelIndices,
                    Storage = d.Storage
                }).ToList();

                string json = JsonSerializer.Serialize(diskList, new JsonSerializerOptions { WriteIndented = true });

                // Atomic save: write to temporary file first, then atomic replace to prevent 0-byte file corruption
                string tempPath = _filePath + ".tmp";
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, _filePath, overwrite: true);

                Console.WriteLine($"[DevMgr] Successfully saved {_devices.Count} devices to {_filePath} (DPAPI encrypted)");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[DevMgr] FAILED to save to {_filePath}: {ex.Message}");
            }
        }
    }
}
