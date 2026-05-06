using MongoDB.Driver;
using MongoDB.Bson;
using System.Security.Cryptography;
using System.Text;
using TvtBridge.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TvtBridge.Services
{
    public class MongoDeviceManager : IDeviceManager
    {
        private readonly IMongoCollection<SavedDevice>? _devices;
        private readonly ILogger<MongoDeviceManager> _logger;

        public MongoDeviceManager(IConfiguration configuration, ILogger<MongoDeviceManager> logger)
        {
            _logger = logger;
            
            // Get connection string from config or fallback to the one found in .env
            var connectionString = configuration.GetValue<string>("MongoDB:Uri") 
                                 ?? "mongodb+srv://vmsDatabase:vmsDatabase123@cluster2.b87woxi.mongodb.net/test";
            
            var databaseName = configuration.GetValue<string>("MongoDB:Database") ?? "test";
            
            try
            {
                var client = new MongoClient(connectionString);
                var database = client.GetDatabase(databaseName);
                _devices = database.GetCollection<SavedDevice>("tvtnvrs");
                
                _logger.LogInformation($"[Mongo] Connected to database: {databaseName}, Collection: tvtnvrs");
                
                // Fire and forget index creation so it doesn't block startup
                _ = System.Threading.Tasks.Task.Run(() => 
                {
                    try 
                    {
                        var indexKeysDefinition = Builders<SavedDevice>.IndexKeys.Ascending(d => d.Id);
                        _devices.Indexes.CreateOne(new CreateIndexModel<SavedDevice>(indexKeysDefinition));
                        _logger.LogInformation("[Mongo] Index initialized successfully.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"[Mongo] Index creation skipped or failed: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Mongo] Failed to initialize MongoDB connection");
                // Don't throw, let the app start even if DB is currently unreachable
            }
        }

        public List<SavedDevice> GetAll(string? ownerId = null)
        {
            if (_devices == null) return new List<SavedDevice>();
            try
            {
                var targetId = ownerId ?? "69020ca5e480f349e9c13b3f";
                var allDevices = new List<SavedDevice>();
                Console.WriteLine($"[Mongo] Fetching for {targetId}...");
                
                // 1. User document check
                try {
                    var userCollection = _devices.Database.GetCollection<BsonDocument>("users");
                    var userFilter = Builders<BsonDocument>.Filter.Or(
                        Builders<BsonDocument>.Filter.Eq("_id", targetId),
                        Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(targetId))
                    );
                    var userDoc = userCollection.Find(userFilter).FirstOrDefault();
                    if (userDoc != null && userDoc.Contains("cameras") && userDoc["cameras"].IsBsonArray) {
                        var cams = userDoc["cameras"].AsBsonArray;
                        foreach (var cam in cams) {
                            if (cam.IsBsonDocument) {
                                var doc = cam.AsBsonDocument;
                                Console.WriteLine($"[Mongo-Cam] Found Cam Doc fields: {string.Join(",", doc.Names)}");
                                var dev = new SavedDevice();
                                MapDocument(doc, dev);
                                dev.Type = "camera"; // Force Camera type from user array
                                allDevices.Add(dev);
                            }
                        }
                    }
                } catch (Exception ex) { Console.WriteLine($"[Mongo] User/Cam Error: {ex.Message}"); }

                // 2. NVR Collection check
                try {
                    var collection = _devices.Database.GetCollection<BsonDocument>("tvtnvrs");
                    var filter = Builders<BsonDocument>.Filter.Or(
                        Builders<BsonDocument>.Filter.Eq("userId", targetId),
                        Builders<BsonDocument>.Filter.Eq("userId", ObjectId.Parse(targetId)),
                        Builders<BsonDocument>.Filter.Eq("ownerId", targetId),
                        Builders<BsonDocument>.Filter.Eq("ownerId", ObjectId.Parse(targetId))
                    );
                    var docs = collection.Find(filter).ToList();
                    foreach (var doc in docs) {
                        var dev = new SavedDevice();
                        MapDocument(doc, dev);
                        dev.Type = "nvr"; // Force NVR type for this collection
                        allDevices.Add(dev);
                    }
                } catch (Exception ex) { Console.WriteLine($"[Mongo] NVR Col Error: {ex.Message}"); }

                // Post-process
                var result = new List<SavedDevice>();
                var seenIds = new HashSet<string>();
                foreach (var dev in allDevices) {
                    if (string.IsNullOrEmpty(dev.Id) || seenIds.Contains(dev.Id)) continue;
                    seenIds.Add(dev.Id);
                    result.Add(dev);
                }
                Console.WriteLine($"[Mongo] Aggregate complete. Count={result.Count}");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Mongo] FATAL CRASH: {ex.Message}");
                _logger.LogError(ex, "[Mongo] GetAll aggregate failed");
                return new List<SavedDevice>();
            }
        }

        public SavedDevice? GetById(string id)
        {
            if (_devices == null) return null;
            try
            {
                // First try direct id search in tvtnvrs
                var dev = _devices.Find(d => d.Id == id).FirstOrDefault();
                if (dev != null) return dev;

                // If not found, search other collections
                string[] collections = { "cameras", "devices", "nvrs" };
                foreach (var colName in collections)
                {
                    try 
                    {
                        var collection = _devices.Database.GetCollection<BsonDocument>(colName);
                        var filter = Builders<BsonDocument>.Filter.Or(
                            Builders<BsonDocument>.Filter.Eq("_id", id),
                            Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id))
                        );
                        
                        var doc = collection.Find(filter).FirstOrDefault();
                        if (doc != null)
                        {
                            var d = new SavedDevice();
                            // Reuse mapping logic (extracted to MapDocument)
                            MapDocument(doc, d);
                            return d;
                        }
                    }
                    catch {}
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Mongo] GetById({id}) failed");
                return null;
            }
        }

        private void MapDocument(BsonDocument doc, SavedDevice dev)
        {
            try {
                string GetStr(params string[] keys) {
                    foreach(var k in keys) 
                    {
                        if (doc.Contains(k) && !doc[k].IsBsonNull) 
                        {
                            var val = doc[k];
                            return val.ToString();
                        }
                    }
                    return "";
                }
                int GetInt(params string[] keys) {
                    foreach(var k in keys) 
                    {
                        if (doc.Contains(k) && !doc[k].IsBsonNull) 
                        {
                            var val = doc[k];
                            // Handle string-encoded integers
                            if (val.IsString && int.TryParse(val.AsString, out int res)) return res;
                            if (val.IsInt32) return val.AsInt32;
                            if (val.IsInt64) return (int)val.AsInt64;
                            if (val.IsDouble) return (int)val.AsDouble;
                            try { return val.ToInt32(); } catch {}
                        }
                    }
                    return 0;
                }

                if (doc.Contains("_id")) dev.Id = doc["_id"].ToString();
                dev.Name = GetStr("name", "Name", "deviceName");
                dev.IpAddress = GetStr("ipAddress", "IpAddress", "ip", "host");
                dev.Port = GetInt("port", "Port", "devicePort");
                dev.Username = GetStr("username", "Username", "user");
                
                // USER REQUIREMENT: Prioritize 'encryptedPassword' then decrypt it. 
                // Legacy fields ('password', 'pwd') may contain old/plain text we should ignore if encrypted one exists.
                var encPass = GetStr("encryptedPassword");
                var rawPass = !string.IsNullOrEmpty(encPass) ? encPass : GetStr("password", "Password", "pwd");

                if (!string.IsNullOrEmpty(rawPass) && rawPass.Length > 28) // IV(12) + Tag(16) = 28
                {
                    try {
                        dev.Password = DecryptPassword(rawPass);
                    } catch {
                        dev.Password = rawPass; // Fallback to raw
                    }
                }
                else {
                    dev.Password = rawPass;
                }

                dev.Type = GetStr("deviceType", "Type", "type", "kind");
                dev.Channels = GetInt("channelCount", "Channels", "channels");
                dev.OwnerId = GetStr("userId", "ownerId", "OwnerId", "associatedUser");
                dev.Status = GetStr("status", "Status", "connectionStatus");
                dev.CloudId = GetStr("cloudId", "CloudId", "szSN", "serialNumber", "SN");
                
                // Map storage if available
                if (doc.Contains("storage") && !doc["storage"].IsBsonNull)
                {
                    try {
                        var storageDoc = doc["storage"].AsBsonDocument;
                        var s = new StorageInfo();
                        
                        long GetL(params string[] keys) {
                            foreach(var k in keys) if (storageDoc.Contains(k)) return storageDoc[k].ToInt64();
                            return 0;
                        }
                        int GetI(params string[] keys) {
                            foreach(var k in keys) if (storageDoc.Contains(k)) return storageDoc[k].ToInt32();
                            return 0;
                        }

                        s.TotalCapacityBytes = GetL("totalCapacityBytes", "TotalCapacityBytes");
                        s.FreeCapacityBytes = GetL("freeCapacityBytes", "FreeCapacityBytes");
                        s.FreeSpaceBytes = GetL("freeSpaceBytes", "FreeSpaceBytes", "freeSpace", "FreeSpace");
                        s.UsedCapacityBytes = GetL("usedCapacityBytes", "UsedCapacityBytes");
                        s.DiskCount = GetI("diskCount", "DiskCount");
                        s.TotalDisks = GetI("totalDisks", "TotalDisks");
                        
                        // Recalculate totals if some are missing
                        if (s.TotalCapacityBytes > 0 && s.FreeSpaceBytes == 0) s.FreeSpaceBytes = s.FreeCapacityBytes;
                        
                        dev.Storage = s;
                    } catch {}
                }

                // Map channels if available
                var chanKey = doc.Contains("channelsList") ? "channelsList" : (doc.Contains("ChannelsList") ? "ChannelsList" : null);
                if (chanKey != null && doc[chanKey].IsBsonArray)
                {
                    try {
                        var arr = doc[chanKey].AsBsonArray;
                        dev.ChannelsList = new List<TvtBridge.Models.ChannelInfo>();
                        foreach (var item in arr)
                        {
                            if (item.IsBsonDocument)
                            {
                                var cDoc = item.AsBsonDocument;
                                var c = new TvtBridge.Models.ChannelInfo();
                                string GetC(params string[] keys) {
                                    foreach(var k in keys) if (cDoc.Contains(k)) return cDoc[k].ToString();
                                    return "";
                                }
                                int GetCI(params string[] keys) {
                                    foreach(var k in keys) if (cDoc.Contains(k)) return cDoc[k].ToInt32();
                                    return 0;
                                }

                                c.Id = GetC("id", "Id");
                                c.DeviceId = GetC("deviceId", "DeviceId");
                                c.Name = GetC("name", "Name");
                                c.ChannelIndex = GetCI("channelId", "ChannelId", "channelIndex", "ChannelIndex");
                                c.ChannelId = c.ChannelIndex; // CRITICAL: This ensures JSON channelId is correctly populated for the Desktop app
                                bool online = false;
                                if (cDoc.Contains("isOnline")) online = cDoc["isOnline"].ToBoolean();
                                else if (cDoc.Contains("IsOnline")) online = cDoc["IsOnline"].ToBoolean();
                                c.IsOnline = online;

                                dev.ChannelsList.Add(c);
                            }
                        }
                    } catch {}
                }

                // ALWAYS prioritize the actual channelsList count if it exists and is populated
                // This prevents legacy 'Channels: 32' raw database fields from overriding the synced list
                if (dev.ChannelsList != null && dev.ChannelsList.Count > 0)
                {
                    dev.Channels = dev.ChannelsList.Count;
                }

                // Sanity check for ports
                if (dev.Port <= 0) dev.Port = 80; 
                if (string.IsNullOrEmpty(dev.Type)) dev.Type = "nvr";
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[Mongo] MapDocument error: {ex.Message}");
            }
        }

        private string DecryptPassword(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return "";
            try {
                // Key from backend .env
                var keyHex = "d2849bfe87bb764e8c0e813c164ddb1e8526d41958584df6aeb9cf75d7abb7f2";
                var key = Convert.FromHexString(keyHex);
                var fullBuf = Convert.FromBase64String(base64);
                
                Console.WriteLine($"[Decrypt] Debug: KeyLen={key.Length}, BufLen={fullBuf.Length}");
                
                if (fullBuf.Length < 28) return base64; // Too short for IV+Tag
                
                var iv = fullBuf[..12];
                var tag = fullBuf[12..28];
                var cipherText = fullBuf[28..];
                var plainText = new byte[cipherText.Length];

                if (key.Length != 16 && key.Length != 24 && key.Length != 32)
                {
                    Console.WriteLine($"[Decrypt] INVALID KEY SIZE: {key.Length}");
                    return base64;
                }

                using var aes = new AesGcm(key, 16); // Tag size is 16 bytes (128 bits)
                aes.Decrypt(iv, cipherText, tag, plainText);
                
                string res = Encoding.UTF8.GetString(plainText);
                Console.WriteLine($"[Decrypt] Success! RawLen={base64.Length}, ResultLen={res.Length}, StartsWith={res.Substring(0, Math.Min(res.Length, 1))}");
                return res;
            } catch (Exception ex) {
                Console.WriteLine($"[Decrypt] FAILED! Ex: {ex.Message}. Base64Len={base64.Length}");
                _logger.LogWarning($"[Decrypt] Failed: {ex.Message}");
                return base64; // Fallback
            }
        }

        public void Add(SavedDevice device)
        {
            if (device == null || _devices == null) return;
            
            try
            {
                // Ensure ID is a valid 24-character hex string for BsonType.ObjectId
                if (string.IsNullOrEmpty(device.Id) || device.Id.Length != 24 || !System.Text.RegularExpressions.Regex.IsMatch(device.Id, "^[0-9a-fA-F]+$"))
                {
                    device.Id = ObjectId.GenerateNewId().ToString();
                }

                _devices.ReplaceOne(
                    d => d.Id == device.Id, 
                    device, 
                    new ReplaceOptions { IsUpsert = true }
                );
                _logger.LogInformation($"[Mongo] Added/Updated device: {device.Name} ({device.Id})");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Mongo] Add failed");
            }
        }

        public void Remove(string id)
        {
            if (_devices == null) return;
            try
            {
                var result = _devices.DeleteOne(d => d.Id == id);
                if (result.DeletedCount > 0)
                    _logger.LogInformation($"[Mongo] Removed device with id: {id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Mongo] Remove({id}) failed");
            }
        }

        public void Update(string id, SavedDevice device)
        {
            if (device == null || _devices == null) return;
            
            try
            {
                device.UpdatedAt = DateTime.UtcNow;
                _logger.LogInformation($"[Mongo] Attempting update for {device.Name} (ID: {id})");

                string[] collections = { "tvtnvrs", "cameras", "devices", "nvrs" };
                bool updated = false;

                // Create a flexible filter that works for both string IDs and ObjectIds
                FilterDefinition<SavedDevice> GetFilter(string targetId)
                {
                    var builder = Builders<SavedDevice>.Filter;
                    try {
                        return builder.Or(
                            builder.Eq(d => d.Id, targetId),
                            builder.Eq("_id", targetId),
                            builder.Eq("_id", ObjectId.Parse(targetId))
                        );
                    } catch {
                        return builder.Or(
                            builder.Eq(d => d.Id, targetId),
                            builder.Eq("_id", targetId)
                        );
                    }
                }

                foreach (var colName in collections)
                {
                    try 
                    {
                        var collection = _devices.Database.GetCollection<SavedDevice>(colName);
                        var filter = GetFilter(id);
                        
                        var result = collection.ReplaceOne(filter, device);
                        if (result.MatchedCount > 0)
                        {
                            _logger.LogInformation($"[Mongo] Matched in {colName}. Modified: {result.ModifiedCount}");
                            updated = true;
                            // Also do a raw update for common fields just to be absolutely sure about consistency
                            UpdateRawDocument(colName, id, device);
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogDebug($"[Mongo] Collection {colName} update process failed: {ex.Message}");
                    }
                }

                if (!updated)
                {
                    _logger.LogWarning($"[Mongo] Device {id} not found in targeted collections. Adding to primary collection 'tvtnvrs' as fallback.");
                    _devices.ReplaceOne(d => d.Id == id, device, new ReplaceOptions { IsUpsert = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Mongo] Update({id}) fatal failure");
            }
        }

        private void UpdateRawDocument(string collectionName, string id, SavedDevice device)
        {
            if (_devices == null) return;
            try
            {
                var collection = _devices.Database.GetCollection<BsonDocument>(collectionName);
                
                FilterDefinition<BsonDocument> filter;
                try {
                    var filters = new List<FilterDefinition<BsonDocument>> { Builders<BsonDocument>.Filter.Eq("_id", id) };
                    if (!string.IsNullOrEmpty(id) && id.Length == 24) 
                    {
                        filters.Add(Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id)));
                    }
                    filter = Builders<BsonDocument>.Filter.Or(filters);
                } catch {
                    filter = Builders<BsonDocument>.Filter.Eq("_id", id);
                }

                // Update common naming variations to ensure we catch the right field
                var update = Builders<BsonDocument>.Update
                    .Set("name", device.Name)
                    .Set("Name", device.Name)
                    .Set("deviceName", device.Name)
                    .Set("ipAddress", device.IpAddress)
                    .Set("IpAddress", device.IpAddress)
                    .Set("ip", device.IpAddress)
                    .Set("password", device.Password)
                    .Set("Password", device.Password)
                    .Set("pwd", device.Password)
                    .Set("user", device.Username)
                    .Set("username", device.Username)
                    .Set("Username", device.Username)
                    .Set("status", device.Status)
                    .Set("cloudId", device.CloudId)
                    .Set("CloudId", device.CloudId)
                    .Set("szSN", device.CloudId)
                    .Set("serialNumber", device.CloudId)
                    .Set("updatedAt", device.UpdatedAt);

                var res = collection.UpdateOne(filter, update);
                _logger.LogInformation($"[Mongo] Raw update in {collectionName}: Matched={res.MatchedCount}, Modified={res.ModifiedCount}");
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[Mongo] Raw update process error in {collectionName}: {ex.Message}");
            }
        }
    }
}
