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
        public const string AdminUserId = "69020ca5e480f349e9c13b3f"; // Updated to match actual DB record

        public MongoDeviceManager(IConfiguration configuration, ILogger<MongoDeviceManager> logger)
        {
            _logger = logger;
            
            // Get connection string from config or fallback to the one found in .env
            var connectionString = configuration.GetValue<string>("MongoDB:Uri")
                                 ?? "mongodb://localhost:27017";

            var databaseName = configuration.GetValue<string>("MongoDB:Database") ?? "test";

            try
            {
                var client = new MongoClient(connectionString);
                var database = client.GetDatabase(databaseName);
                _devices = database.GetCollection<SavedDevice>("users"); // Optimized for unified user-arrays

                _logger.LogInformation($"[Mongo] Connected to database: {databaseName}, Collection: users");

                // ENSURE INDEX ONLY: Just make sure IDs are fast, don't migrate anything
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var indexKeysDefinition = Builders<SavedDevice>.IndexKeys.Ascending(d => d.Id);
                        await _devices.Indexes.CreateOneAsync(new CreateIndexModel<SavedDevice>(indexKeysDefinition));
                    }
                    catch { }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Mongo] Failed to initialize MongoDB connection");
            }
        }

        public List<SavedDevice> GetAll(string? ownerId = null)
        {
            if (_devices == null) return new List<SavedDevice>();
            try
            {
                var targetId = ownerId?.Trim();
                if (string.IsNullOrEmpty(targetId) || targetId.ToLower() == "all" || targetId == "undefined" || targetId == "null") 
                {
                    _logger.LogInformation($"[Mongo] Mapping global fetch to Admin context: {AdminUserId}");
                    targetId = AdminUserId; 
                }
                
                var allDevices = new List<SavedDevice>();
                Console.WriteLine($"[Mongo] Fetching for {targetId}...");

                // 1. User document check
                var userDocs = new List<BsonDocument>();
                var userCollection = _devices.Database.GetCollection<BsonDocument>("users");
                var assignedDeviceIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // Check if the target user has an Admin role or assigned devices
                bool isUserAdmin = false;
                if (targetId == AdminUserId || targetId == "all")
                {
                    isUserAdmin = true;
                }
                else
                {
                    try
                    {
                        var targetUserFilter = Builders<BsonDocument>.Filter.Or(
                            Builders<BsonDocument>.Filter.Eq("username", targetId),
                            Builders<BsonDocument>.Filter.Eq("_id", targetId)
                        );
                        if (targetId.Length == 24 && System.Text.RegularExpressions.Regex.IsMatch(targetId, "^[0-9a-fA-F]+$"))
                        {
                            try { targetUserFilter = Builders<BsonDocument>.Filter.Or(targetUserFilter, Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(targetId))); } catch { }
                        }
                        var targetUserDoc = userCollection.Find(targetUserFilter).FirstOrDefault();
                        if (targetUserDoc != null)
                        {
                            if (targetUserDoc.Contains("role"))
                            {
                                string role = targetUserDoc["role"]?.ToString() ?? "";
                                if (role.Equals("admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    isUserAdmin = true;
                                    _logger.LogInformation($"[Mongo] User {targetId} has Admin role. Elevating to global fetch.");
                                }
                            }
                            if (targetUserDoc.Contains("assignedDeviceIds") && targetUserDoc["assignedDeviceIds"].IsBsonArray)
                            {
                                foreach (var item in targetUserDoc["assignedDeviceIds"].AsBsonArray)
                                {
                                    var idStr = item.AsString ?? item.ToString();
                                    if (!string.IsNullOrEmpty(idStr)) assignedDeviceIds.Add(idStr);
                                }
                            }
                        }

                        // Check all local_users.json fallback paths
                        string[] localPaths = new[]
                        {
                            System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TvtBridge", "local_users.json"),
                            System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ColorOnVms", "local_users.json"),
                            System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VmsEnterprise", "local_users.json"),
                            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "local_users.json")
                        };
                        foreach (var localUsersPath in localPaths)
                        {
                            if (System.IO.File.Exists(localUsersPath))
                            {
                                try
                                {
                                    var json = System.IO.File.ReadAllText(localUsersPath);
                                    var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                                    var users = System.Text.Json.JsonSerializer.Deserialize<List<SavedUser>>(json, opts);
                                    var localUser = users?.FirstOrDefault(u => u.Id == targetId || u.Username.Equals(targetId, StringComparison.OrdinalIgnoreCase));
                                    if (localUser != null)
                                    {
                                        if (localUser.Role.Equals("admin", StringComparison.OrdinalIgnoreCase)) isUserAdmin = true;
                                        if (localUser.AssignedDeviceIds != null)
                                        {
                                            foreach (var devId in localUser.AssignedDeviceIds)
                                            {
                                                if (!string.IsNullOrEmpty(devId)) assignedDeviceIds.Add(devId);
                                            }
                                        }
                                        if (assignedDeviceIds.Count > 0) break;
                                    }
                                }
                                catch { }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"[Mongo] Failed to verify role/assigned devices for user {targetId}: {ex.Message}");
                    }
                }

                try
                {
                    // Always load all user documents containing hardware definitions
                    userDocs = userCollection.Find(_ => true).ToList();
                    _logger.LogInformation($"[Mongo] DB Response: Retrieved {userDocs.Count} user hardware containers.");
                }
                catch (Exception ex) 
                { 
                    _logger.LogWarning($"[Mongo] User fetch error: {ex.Message}");
                }

                try
                {
                    foreach (var userDoc in userDocs)
                    {
                        // 1a. Process Cameras
                        if (userDoc.Contains("cameras") && userDoc["cameras"].IsBsonArray)
                        {
                            foreach (var cam in userDoc["cameras"].AsBsonArray)
                            {
                                if (cam.IsBsonDocument)
                                {
                                    var doc = cam.AsBsonDocument;
                                    var dev = new SavedDevice();
                                    MapDocument(doc, dev, userDoc["_id"].ToString());
                                    if (string.IsNullOrEmpty(dev.Type)) dev.Type = "camera";
                                    allDevices.Add(dev);
                                }
                            }
                        }

                        // 1b. Process NVR/DVRs
                        if (userDoc.Contains("nvrDvr") && userDoc["nvrDvr"].IsBsonArray)
                        {
                            foreach (var nvr in userDoc["nvrDvr"].AsBsonArray)
                            {
                                if (nvr.IsBsonDocument)
                                {
                                    var doc = nvr.AsBsonDocument;
                                    var dev = new SavedDevice();
                                    MapDocument(doc, dev, userDoc["_id"].ToString());
                                    if (string.IsNullOrEmpty(dev.Type)) dev.Type = "nvr";
                                    allDevices.Add(dev);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { Console.WriteLine($"[Mongo] User/Array Fetch Error: {ex.Message}"); }

                if (!isUserAdmin && assignedDeviceIds.Count > 0)
                {
                    allDevices = allDevices.Where(d => 
                        assignedDeviceIds.Contains(d.Id) || 
                        (!string.IsNullOrEmpty(d.CloudId) && assignedDeviceIds.Contains(d.CloudId)) || 
                        (!string.IsNullOrEmpty(d.IpAddress) && assignedDeviceIds.Contains(d.IpAddress))
                    ).ToList();
                    _logger.LogInformation($"[Mongo] Filtered to {allDevices.Count} explicitly assigned devices for user {targetId}.");
                }

                // Post-process: Deduplicate by ID, IP, and CloudId (P2P devices with same placeholder IP must stay separate)
                var result = new List<SavedDevice>();
                var seenIds = new HashSet<string>();
                var ipGroups = allDevices.GroupBy(d => string.IsNullOrEmpty(d.CloudId) ? d.IpAddress : $"p2p_{d.CloudId}").ToList();

                foreach (var group in ipGroups)
                {
                    if (string.IsNullOrEmpty(group.Key)) {
                        foreach(var dev in group) if (!string.IsNullOrEmpty(dev.Id) && seenIds.Add(dev.Id)) result.Add(dev);
                        continue;
                    }
                    // Post-Process: Calculate a "Quality Score" for each device in the group to pick the winner
                    var best = group.OrderByDescending(d => {
                        int score = 0;
                        // 1. Priority: Has explicit channel names that are NOT 'Channel X'
                        if (d.ChannelsList != null && d.ChannelsList.Count > 0) {
                            score += 100;
                            if (d.ChannelsList.Any(c => !string.IsNullOrEmpty(c.Name) && !c.Name.StartsWith("Channel", StringComparison.OrdinalIgnoreCase))) 
                                score += 500; // Found real names!
                        }
                        // 2. Priority: Explicit User Ownership
                        if (!string.IsNullOrEmpty(d.OwnerId) && d.OwnerId != "all") score += 50;
                        // 3. Priority: Device has a custom name (not just its IP)
                        if (!string.IsNullOrEmpty(d.Name) && d.Name != d.IpAddress) score += 20;

                        return score;
                    })
                    .ThenByDescending(d => d.UpdatedAt)
                    .FirstOrDefault();

                    if (best != null && !string.IsNullOrEmpty(best.Id) && seenIds.Add(best.Id)) result.Add(best);
                }
                _logger.LogInformation($"[Mongo] Aggregate complete. Deduplicated from {allDevices.Count} to {result.Count}.");

                if (!isUserAdmin && targetId != "all" && targetId != AdminUserId && !string.IsNullOrEmpty(targetId))
                {
                    if (assignedDeviceIds.Count > 0)
                    {
                        result = result.Where(d => 
                            assignedDeviceIds.Contains(d.Id) || 
                            assignedDeviceIds.Contains(d.Name) || 
                            (!string.IsNullOrEmpty(d.IpAddress) && assignedDeviceIds.Contains(d.IpAddress)) ||
                            (!string.IsNullOrEmpty(d.CloudId) && assignedDeviceIds.Contains(d.CloudId))
                        ).ToList();
                        _logger.LogInformation($"[Mongo] Scoped to {result.Count} devices matching assignedDeviceIds for {targetId}.");
                    }
                    else
                    {
                        result.Clear();
                        _logger.LogInformation($"[Mongo] User {targetId} has 0 assigned devices. Returning empty list.");
                    }
                }

                // NOTE: No global fallback — if a non-admin user has no devices registered,
                // return an empty list. Do NOT fall back to GetAll("all") as that would
                // expose all other users' devices to this user.
                if (result.Count == 0 && targetId != "all")
                {
                    _logger.LogInformation($"[Mongo] No devices found for ownerId={targetId}. Returning empty list (no cross-user fallback).");
                }

                // Do not strip valid channel lists so all configured cameras are preserved for the UI
                foreach (var dev in result)
                {
                    if (dev.ChannelsList != null && dev.ChannelsList.Count > 0)
                    {
                        if (dev.ChannelsList.All(c => string.IsNullOrWhiteSpace(c.Name)))
                        {
                            dev.ChannelsList = new List<TvtBridge.Models.ChannelInfo>();
                        }
                    }
                }

                // Trigger async DB migration to permanently purge duplicates and stored default channel lists
                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try { await RunMigrationAsync(); } catch { }
                });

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
            if (string.IsNullOrEmpty(id)) return null;
            id = id.Trim();
            if (_devices == null) return null;
            try
            {
                // Search for the device in ALL users' arrays (Cameras and NVRs)
                var usersCol = _devices.Database.GetCollection<BsonDocument>("users");
                var users = usersCol.Find(Builders<BsonDocument>.Filter.Empty).ToList();
                
                foreach (var userDoc in users)
                {
                    // 1. Check Cameras
                    if (userDoc.Contains("cameras") && userDoc["cameras"].IsBsonArray)
                    {
                        foreach (var cam in userDoc["cameras"].AsBsonArray)
                        {
                            if (cam.IsBsonDocument)
                            {
                                var doc = cam.AsBsonDocument;
                                if (doc.Contains("_id") && doc["_id"].ToString() == id)
                                {
                                    var dev = new SavedDevice();
                                    MapDocument(doc, dev, userDoc["_id"].ToString());
                                    return dev;
                                }
                            }
                        }
                    }

                    // 2. Check NVRs
                    if (userDoc.Contains("nvrDvr") && userDoc["nvrDvr"].IsBsonArray)
                    {
                        foreach (var nvr in userDoc["nvrDvr"].AsBsonArray)
                        {
                            if (nvr.IsBsonDocument)
                            {
                                var doc = nvr.AsBsonDocument;
                                if (doc.Contains("_id") && doc["_id"].ToString() == id)
                                {
                                    var dev = new SavedDevice();
                                    MapDocument(doc, dev, userDoc["_id"].ToString());
                                    return dev;
                                }
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[Mongo] GetById({id}) failed");
                return null;
            }
        }

        public void UpdateStatus(string id, string status)
        {
            if (_devices == null || string.IsNullOrEmpty(id)) return;
            try
            {
                // Update embedded arrays in users collection (Cameras and NVRs are stored here)
                {
                    var usersCol = _devices.Database.GetCollection<BsonDocument>("users");
                    bool isOnlineJson = status.ToLower() == "online";

                    // Update multiple fields for UI consistency
                    var update = Builders<BsonDocument>.Update
                        .Set("cameras.$[elem].status", status)
                        .Set("cameras.$[elem].isOnline", isOnlineJson)
                        .Set("cameras.$[elem].Online", isOnlineJson)
                        .Set("cameras.$[elem].lastChecked", DateTime.UtcNow);

                    var arrayMatchCriteria = new List<BsonDocument>();
                    arrayMatchCriteria.Add(new BsonDocument("elem._id", BsonValue.Create(id)));
                    if (id.Length == 24 && ObjectId.TryParse(id, out var oid))
                    {
                        arrayMatchCriteria.Add(new BsonDocument("elem._id", BsonValue.Create(oid)));
                    }

                    var elemFilter = new BsonDocument("$or", new BsonArray(arrayMatchCriteria));

                    var options = new UpdateOptions
                    {
                        ArrayFilters = new[] { new BsonDocumentArrayFilterDefinition<BsonDocument>(elemFilter) }
                    };

                    // 1. Target exactly the users that HAVE this device in their 'cameras' array
                    var camFilterObj = new List<FilterDefinition<BsonDocument>>();
                    camFilterObj.Add(Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("cameras", Builders<BsonValue>.Filter.Eq("_id", id)));
                    if (id.Length == 24 && ObjectId.TryParse(id, out var oid2))
                    {
                        camFilterObj.Add(Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("cameras", Builders<BsonValue>.Filter.Eq("_id", oid2)));
                    }
                    var camFilter = Builders<BsonDocument>.Filter.Or(camFilterObj);

                    var resC = usersCol.UpdateMany(camFilter, update, options);

                    // 2. Target exactly the users that HAVE this device in their 'nvrDvr' array
                    var updateNvr = Builders<BsonDocument>.Update
                        .Set("nvrDvr.$[elem].status", status)
                        .Set("nvrDvr.$[elem].isOnline", isOnlineJson)
                        .Set("nvrDvr.$[elem].Online", isOnlineJson);

                    if (!isOnlineJson)
                    {
                        updateNvr = updateNvr
                            .Set("nvrDvr.$[elem].channelsList.$[].Online", false)
                            .Set("nvrDvr.$[elem].channelsList.$[].IsOnline", false)
                            .Set("nvrDvr.$[elem].channelsList.$[].isOnline", false);
                    }

                    var nvrFilterObj = new List<FilterDefinition<BsonDocument>>();
                    nvrFilterObj.Add(Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("nvrDvr", Builders<BsonValue>.Filter.Eq("_id", id)));
                    if (id.Length == 24 && ObjectId.TryParse(id, out var oid3))
                    {
                        nvrFilterObj.Add(Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("nvrDvr", Builders<BsonValue>.Filter.Eq("_id", oid3)));
                    }
                    var nvrFilter = Builders<BsonDocument>.Filter.Or(nvrFilterObj);

                    var resN = usersCol.UpdateMany(nvrFilter, updateNvr, options);

                    _logger.LogInformation($"[Mongo] UpdateStatus({id} -> {status}) completed. Cameras Modified: {resC.ModifiedCount}, NVRs Modified: {resN.ModifiedCount}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Mongo] Error updating status for {id}: {ex.Message}");
            }
        }



        private void MapDocument(BsonDocument doc, SavedDevice dev, string? ownerId = null)
        {
            try
            {
                string GetStr(params string[] keys)
                {
                    foreach (var k in keys)
                    {
                        if (doc.Contains(k) && !doc[k].IsBsonNull)
                        {
                            var val = doc[k];
                            return val?.ToString() ?? "";
                        }
                    }
                    return "";
                }
                int GetInt(params string[] keys)
                {
                    foreach (var k in keys)
                    {
                        if (doc.Contains(k) && !doc[k].IsBsonNull)
                        {
                            var val = doc[k];
                            // Handle string-encoded integers
                            if (val.IsString && int.TryParse(val.AsString, out int res)) return res;
                            if (val.IsInt32) return val.AsInt32;
                            if (val.IsInt64) return (int)val.AsInt64;
                            if (val.IsDouble) return (int)val.AsDouble;
                            try { return val.ToInt32(); } catch { }
                        }
                    }
                    return 0;
                }

                if (doc.Contains("_id"))
                {
                    dev.Id = doc["_id"]?.ToString() ?? "";
                }
                else
                {
                    // Fallback ID generation for embedded devices (e.g. from users collection)
                    string name = GetStr("name", "Name", "deviceName", "szName");
                    string ip = GetStr("ipAddress", "IpAddress", "ip", "host", "szIP", "szHost");
                    string uId = ownerId ?? "unknown";
                    dev.Id = $"embedded_{uId}_{name}_{ip}".Replace(" ", "_");
                }

                dev.Name = GetStr("name", "Name", "deviceName", "szName").Trim();
                var rawIp = GetStr("ipAddress", "IpAddress", "ip", "host", "szIP", "szHost").Trim();
                if (rawIp.Contains(":")) 
                {
                    var parts = rawIp.Split(':');
                    dev.IpAddress = parts[0];
                    if (int.TryParse(parts[1], out int p)) dev.Port = p;
                }
                else { dev.IpAddress = rawIp; }
                dev.Port = GetInt("port", "Port", "devicePort", "nVPort", "nPort");

                // Consolidate Username/Password (fetch correct keys)
                dev.Username = GetStr("username", "Username", "user", "szUser", "szUserName");

                _logger.LogDebug($"[Mongo] Mapping {dev.Id}: Name='{dev.Name}', IP={dev.IpAddress}:{dev.Port}, User='{dev.Username}'");

                // USER REQUIREMENT: Consolidation of password/pwd
                var encPass = GetStr("encryptedPassword");
                var rawPass = !string.IsNullOrEmpty(encPass) ? encPass : GetStr("password", "Password", "pwd", "szPassword", "szPwd");

                if (!string.IsNullOrEmpty(rawPass) && rawPass.Length > 28) // IV(12) + Tag(16) = 28
                {
                    try
                    {
                        dev.Password = DecryptPassword(rawPass);
                    }
                    catch
                    {
                        dev.Password = rawPass; // Fallback to raw
                    }
                }
                else
                {
                    dev.Password = rawPass;
                }

                int channels = GetInt("channels", "Channels", "channelCount", "nChannelCount", "nChanNum");
                if (channels <= 0)
                {
                    if (doc.Contains("channelsList") && doc["channelsList"].IsBsonArray)
                        channels = doc["channelsList"].AsBsonArray.Count;
                    else if (doc.Contains("channels") && doc["channels"].IsBsonArray)
                        channels = doc["channels"].AsBsonArray.Count;
                    else
                        channels = 1; // Default for standalone
                }
                dev.Channels = channels;

                string type = GetStr("type", "Type", "deviceType", "kind");

                // REFINEMENT: If it's a single-channel device on port 9008, it's almost certainly a camera
                // regardless of what the 'type' field says (legacy data often defaults to 'nvr')
                if (string.IsNullOrEmpty(type) || (type.ToLower() == "nvr" && dev.Channels == 1 && dev.Port == 9008) || (type.ToLower() == "camera" && dev.Channels > 1))
                {
                    if (dev.Port == 9008 && dev.Channels == 1) type = "camera";
                    else if (dev.Port == 6036 || dev.Channels > 1) type = "nvr";
                    else if (string.IsNullOrEmpty(type)) type = (dev.Channels > 1) ? "nvr" : "camera";
                }
                dev.Type = type;
                var oId = GetStr("userId", "ownerId", "OwnerId", "associatedUser");
                dev.OwnerId = string.IsNullOrEmpty(oId) ? AdminUserId : oId;
                dev.Status = GetStr("status", "Status", "connectionStatus").Trim();
                dev.CloudId = GetStr("cloudId", "CloudId", "szSN", "serialNumber", "SN").Trim();
                dev.ConnectionMode = GetStr("connectionMode", "ConnectionMode").Trim().ToLower();
                if (string.IsNullOrEmpty(dev.ConnectionMode) || dev.ConnectionMode == "lan")
                {
                    if (!string.IsNullOrEmpty(dev.CloudId) && (string.IsNullOrEmpty(dev.IpAddress) || dev.IpAddress == "p2p.tvt.com"))
                    {
                        dev.ConnectionMode = "p2p";
                    }
                    else if (string.IsNullOrEmpty(dev.ConnectionMode))
                    {
                        dev.ConnectionMode = "lan";
                    }
                }
                
                // Ensure CloudId is uppercase but DO NOT replace O with 0
                if (!string.IsNullOrEmpty(dev.CloudId)) {
                    dev.CloudId = dev.CloudId.ToUpper();
                }

                _logger.LogDebug($"[Mongo] Mapping {dev.Id}: Name='{dev.Name}', IP={dev.IpAddress}:{dev.Port}, User='{dev.Username}', SN={dev.CloudId}");
                if (doc.Contains("storage") && !doc["storage"].IsBsonNull)
                {
                    try
                    {
                        var storageDoc = doc["storage"].AsBsonDocument;
                        var s = new StorageInfo();

                        long GetL(params string[] keys)
                        {
                            foreach (var k in keys) if (storageDoc.Contains(k)) return storageDoc[k].ToInt64();
                            return 0;
                        }
                        int GetI(params string[] keys)
                        {
                            foreach (var k in keys) if (storageDoc.Contains(k)) return storageDoc[k].ToInt32();
                            return 0;
                        }

                        s.TotalCapacityBytes = GetL("totalCapacityBytes", "TotalCapacityBytes");
                        s.FreeCapacityBytes = GetL("freeCapacityBytes", "FreeCapacityBytes");
                        s.FreeSpaceBytes = GetL("freeSpaceBytes", "FreeSpaceBytes", "freeSpace", "FreeSpace");
                        s.UsedCapacityBytes = GetL("usedCapacityBytes", "UsedCapacityBytes");
                        s.DiskCount = GetI("diskCount", "DiskCount");
                        s.TotalDisks = GetI("totalDisks", "TotalDisks");

                        // Disk array is removed if empty/null to save bandwidth as requested

                        // Recalculate totals if some are missing
                        if (s.TotalCapacityBytes > 0 && s.FreeSpaceBytes == 0) s.FreeSpaceBytes = s.FreeCapacityBytes;

                        dev.Storage = s;
                    }
                    catch { }
                }

                // Map channels if available
                var chanKey = doc.Contains("channelsList") ? "channelsList" : (doc.Contains("ChannelsList") ? "ChannelsList" : (doc.Contains("channels") ? "channels" : null));
                if (chanKey != null && doc[chanKey].IsBsonArray)
                {
                    try
                    {
                        var arr = doc[chanKey].AsBsonArray;
                        dev.ChannelsList = new List<TvtBridge.Models.ChannelInfo>();
                        _logger.LogDebug($"[MongoMap] Loading {arr.Count} channels from field '{chanKey}' for {dev.Name}");
                        foreach (var item in arr)
                        {
                            if (item.IsBsonDocument)
                            {
                                var cDoc = item.AsBsonDocument;
                                var c = new TvtBridge.Models.ChannelInfo();
                                string GetC(params string[] keys)
                                {
                                    foreach (var k in keys) if (cDoc.Contains(k)) return cDoc[k]?.ToString() ?? "";
                                    return "";
                                }
                                int GetCI(params string[] keys)
                                {
                                    foreach (var k in keys) if (cDoc.Contains(k)) return cDoc[k].ToInt32();
                                    return 0;
                                }

                                c.DeviceId = GetC("deviceId", "DeviceId");
                                if (string.IsNullOrEmpty(c.DeviceId)) c.DeviceId = dev.Id;

                                c.ChannelIndex = GetCI("channelId", "ChannelId", "channelIndex", "ChannelIndex");
                                c.ChannelId = c.ChannelIndex; // CRITICAL: This ensures JSON channelId is correctly populated for the Desktop app

                                c.Id = GetC("id", "Id");
                                if (string.IsNullOrEmpty(c.Id)) c.Id = $"{c.DeviceId}_{c.ChannelIndex}";

                                c.Name = GetC("name", "Name");
                                bool online = true; // default to true if missing
                                if (cDoc.Contains("isOnline")) online = cDoc["isOnline"].ToBoolean();
                                else if (cDoc.Contains("IsOnline")) online = cDoc["IsOnline"].ToBoolean();
                                else if (cDoc.Contains("Online")) online = cDoc["Online"].ToBoolean();
                                else if (cDoc.Contains("online")) online = cDoc["online"].ToBoolean();
                                c.IsOnline = online;
                                c.Online = online;
                                dev.ChannelsList.Add(c);
                            }
                        }
                        
                        // REFINEMENT: If channelCount was 0 but we found channels in the list, update the count
                        if (dev.Channels == 0 && dev.ChannelsList.Count > 0)
                        {
                            dev.Channels = dev.ChannelsList.Count;
                        }
                    }
                    catch { }
                }

                // Sanity check for ports
                if (dev.Port <= 0) dev.Port = 80;
                if (string.IsNullOrEmpty(dev.Type)) dev.Type = "nvr";

                _logger.LogDebug($"[MongoMap] Finalizing mapping for {dev.Name}. Type={dev.Type}, Channels={dev.Channels}, ListCount={dev.ChannelsList?.Count ?? 0}");

            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[Mongo] MapDocument error: {ex.Message}");
            }

        }

        private string DecryptPassword(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return "";
            try
            {
                // Key from backend .env
                var key = Convert.FromHexString(AES_KEY_HEX);
                var fullBuf = Convert.FromBase64String(base64);



                if (fullBuf.Length < 28) return base64; // Too short for IV+Tag

                var iv = fullBuf[..12];
                var tag = fullBuf[12..28];
                var cipherText = fullBuf[28..];
                var plainText = new byte[cipherText.Length];

                if (key.Length != 16 && key.Length != 24 && key.Length != 32)
                {

                    return base64;
                }

                using var aes = new AesGcm(key, 16); // Tag size is 16 bytes (128 bits)
                aes.Decrypt(iv, cipherText, tag, plainText);

                string res = Encoding.UTF8.GetString(plainText);

                return res;
            }
            catch (Exception ex)
            {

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
                device.Id = device.Id.Trim();

                // Secure the password before creating documents
                var plainPass = device.Password;
                device.Password = EncryptPassword(plainPass);

                // Primary and ONLY destination: users collection arrays
                try
                {
                    var usersCol = _devices.Database.GetCollection<BsonDocument>("users");
                    var targetId = (device.OwnerId?.Trim()) ?? AdminUserId;
                    var userFilter = Builders<BsonDocument>.Filter.Eq("_id", targetId);
                    if (targetId.Length == 24 && System.Text.RegularExpressions.Regex.IsMatch(targetId, "^[0-9a-fA-F]+$"))
                    {
                        try { userFilter = Builders<BsonDocument>.Filter.Or(userFilter, Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(targetId))); } catch { }
                    }
                    if (targetId == AdminUserId)
                    {
                        userFilter = Builders<BsonDocument>.Filter.Or(userFilter, Builders<BsonDocument>.Filter.Eq("username", "admin"));
                    }

                    if (device.Channels > 1 && (device.Type?.ToLower() == "camera" || device.Type?.ToLower() == "ipc"))
                    {
                        device.Type = "nvr";
                    }
                    var arrayName = (device.Type?.ToLower() == "camera" || device.Type?.ToLower() == "ipc") ? "cameras" : "nvrDvr";

                    var devDoc = device.ToBsonDocument();
                    if (device.Id.Length == 24 && System.Text.RegularExpressions.Regex.IsMatch(device.Id, "^[0-9a-fA-F]+$"))
                    {
                        try { devDoc["_id"] = ObjectId.Parse(device.Id); } catch { }
                    }

                    // Push to array
                    var update = Builders<BsonDocument>.Update.Push(arrayName, devDoc);
                    var res = usersCol.UpdateOne(userFilter, update);
                    _logger.LogInformation($"[Mongo] Added to users.{arrayName}: {device.Name}. Matched={res.MatchedCount}");

                    // CRITICAL PERSISTENCE GUARANTEE: If the user document was not found (MatchedCount == 0),
                    // explicitly create the user document with the device array so the device is never lost on reload!
                    if (res.MatchedCount == 0)
                    {
                        try
                        {
                            // Try one more fallback by matching the username directly if it's known or derived
                            var fallbackUser = targetId == AdminUserId ? "admin" : $"user_{targetId}";
                            var fallbackFilter = Builders<BsonDocument>.Filter.Eq("username", fallbackUser);
                            res = usersCol.UpdateOne(fallbackFilter, update);

                            if (res.MatchedCount == 0)
                            {
                                var newUserDoc = new BsonDocument
                                {
                                    { "_id", (targetId.Length == 24 && System.Text.RegularExpressions.Regex.IsMatch(targetId, "^[0-9a-fA-F]+$")) ? (BsonValue)ObjectId.Parse(targetId) : (BsonValue)targetId },
                                    { "username", fallbackUser },
                                    { "role", "Admin" },
                                    { "createdAt", DateTime.UtcNow },
                                    { arrayName, new BsonArray { devDoc } }
                                };
                                usersCol.InsertOne(newUserDoc);
                                _logger.LogInformation($"[Mongo] Explicitly created missing user document for OwnerId={targetId} and persisted device successfully.");
                            }
                        }
                        catch (Exception exInner)
                        {
                            _logger.LogWarning($"[Mongo] Fallback user creation logic encountered an issue: {exInner.Message}");
                        }
                    }
                }
                catch (Exception ex) { _logger.LogWarning($"[Mongo] Add to user array failed: {ex.Message}"); }

                // Legacy Mirroring DISABLED as requested
                // Restore plain text for runtime use
                device.Password = plainPass;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Mongo] Add failed");
            }
        }

        public void Remove(string id)
        {
            if (_devices == null || string.IsNullOrEmpty(id)) return;
            try
            {
                bool deleted = false;
                id = id.Trim();

                // Legacy Global Deletion DISABLED as requested (Only User Arrays are managed)
                _logger.LogInformation($"[Mongo] REMOVE({id}): Skipping legacy collections.");

                // 3. Remove from users collection (cameras or nvrDvr arrays)
                try
                {
                    var usersCol = _devices.Database.GetCollection<BsonDocument>("users");

                    // Build target filters to match only documents that contain the device
                    var camFilter = id.Length == 24
                        ? Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("cameras", Builders<BsonValue>.Filter.Or(Builders<BsonValue>.Filter.Eq("_id", id), Builders<BsonValue>.Filter.Eq("_id", ObjectId.Parse(id))))
                        : Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("cameras", Builders<BsonValue>.Filter.Eq("_id", id));

                    var nvrFilter = id.Length == 24
                        ? Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("nvrDvr", Builders<BsonValue>.Filter.Or(Builders<BsonValue>.Filter.Eq("_id", id), Builders<BsonValue>.Filter.Eq("_id", ObjectId.Parse(id))))
                        : Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("nvrDvr", Builders<BsonValue>.Filter.Eq("_id", id));

                    // Build single clean pull filters to remove from array
                    var pullFilter = id.Length == 24
                        ? Builders<BsonDocument>.Filter.Or(Builders<BsonDocument>.Filter.Eq("_id", id), Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id)))
                        : Builders<BsonDocument>.Filter.Eq("_id", id);

                    var pullCams = Builders<BsonDocument>.Update.PullFilter("cameras", pullFilter);
                    var pullNvrs = Builders<BsonDocument>.Update.PullFilter("nvrDvr", pullFilter);

                    var rC = usersCol.UpdateMany(camFilter, pullCams);
                    var rN = usersCol.UpdateMany(nvrFilter, pullNvrs);

                    if (rC.ModifiedCount > 0 || rN.ModifiedCount > 0) deleted = true;
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"[Mongo] Remove({id}) inner array updates failed: {ex.Message}");
                }

                if (!deleted)
                    _logger.LogWarning($"[Mongo] Remove({id}): device not found in any collection.");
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
                _logger.LogInformation($"[Mongo] UPDATE({id}): Strictly targeting User Arrays.");
                bool updated = false;

                // 2. Update embedded arrays in users collection
                try
                {
                    var usersCol = _devices.Database.GetCollection<BsonDocument>("users");

                    // Convert device to BsonDocument for embedded update
                    var plainPass = device.Password;
                    device.Password = EncryptPassword(plainPass);
                    var devDoc = device.ToBsonDocument();
                    device.Password = plainPass; // Restore plain text for runtime use

                    var objectId = id.Length == 24 ? (object)ObjectId.Parse(id) : null;
                    if (devDoc.Contains("_id") && devDoc["_id"].IsString && devDoc["_id"].AsString.Length == 24)
                        devDoc["_id"] = ObjectId.Parse(devDoc["_id"].AsString);
                    else if (objectId != null)
                         devDoc["_id"] = (ObjectId)objectId;

                    // CRITICAL: Robust filter to find the device inside any user's 'cameras' or 'nvrDvr' array.
                    // We must be careful NOT to match other devices sharing the same placeholder IP (p2p.tvt.com).
                    var arrayMatchCriteria = new List<BsonDocument>();
                    
                    // 1. Primary Match: Unique ID (String or ObjectId)
                    arrayMatchCriteria.Add(new BsonDocument("elem._id", BsonValue.Create(id)));
                    if (id.Length == 24 && ObjectId.TryParse(id, out var oid)) {
                        arrayMatchCriteria.Add(new BsonDocument("elem._id", BsonValue.Create(oid)));
                    }

                    // 2. Secondary Fallback: Only use fuzzy matching if ID match fails (for legacy migration)
                    // But for P2P devices (IP contains 'p2p' or is empty), we MUST avoid IP-only matching.
                    if (!string.IsNullOrEmpty(device.IpAddress) && !device.IpAddress.Contains("p2p", StringComparison.OrdinalIgnoreCase))
                    {
                        var ipRegex = new BsonRegularExpression("^" + System.Text.RegularExpressions.Regex.Escape(device.IpAddress) + "(:.*)?$", "i");
                        arrayMatchCriteria.Add(new BsonDocument("elem.ipAddress", ipRegex));
                    }

                    var elemFilter = new BsonDocument("$or", new BsonArray(arrayMatchCriteria));

                    var options = new UpdateOptions
                    {
                        ArrayFilters = new[] { new BsonDocumentArrayFilterDefinition<BsonDocument>(elemFilter) }
                    };

                    // PREVENT CONFLICT: Remove legacy or redundant fields, but PRESERVE primary identifiers.
                    devDoc.Remove("encryptedPassword");
                    devDoc.Remove("pwd");
                    devDoc.Remove("Password");
                    devDoc.Remove("szPassword");
                    devDoc.Remove("user");
                    devDoc.Remove("szUser");
                    devDoc.Remove("szSN");
                    devDoc.Remove("serialNumber");
                    
                    // DO NOT remove ipAddress, Name, or Port - these are required for identification and UI display.
                    // devDoc.Remove("IpAddress"); // Already handled by JSON casing
                    // devDoc.Remove("ip"); // Avoid deleting if it's the only one present

                    bool hasChannels = devDoc.Contains("channelsList") && devDoc["channelsList"].IsBsonArray && devDoc["channelsList"].AsBsonArray.Count > 0;
                    _logger.LogInformation($"[Mongo] Update {id}: doc has channelsList={hasChannels} (Count={(hasChannels ? devDoc["channelsList"].AsBsonArray.Count : 0)})");

                    // Safely update 'cameras' array only where the device exists
                    var camFilterMatch = objectId != null 
                        ? Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("cameras", 
                            Builders<BsonValue>.Filter.Or(
                                Builders<BsonValue>.Filter.Eq("_id", id),
                                Builders<BsonValue>.Filter.Eq("_id", (ObjectId)objectId)
                            ))
                        : Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("cameras", 
                            Builders<BsonValue>.Filter.Eq("_id", id));

                    var camUpdate = Builders<BsonDocument>.Update.Set("cameras.$[elem]", devDoc);
                    var resultC = usersCol.UpdateMany(camFilterMatch, camUpdate, options);

                    // Safely update 'nvrDvr' array only where the device exists
                    var nvrFilterMatch = objectId != null 
                        ? Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("nvrDvr", 
                            Builders<BsonValue>.Filter.Or(
                                Builders<BsonValue>.Filter.Eq("_id", id),
                                Builders<BsonValue>.Filter.Eq("_id", (ObjectId)objectId)
                            ))
                        : Builders<BsonDocument>.Filter.ElemMatch<BsonValue>("nvrDvr", 
                            Builders<BsonValue>.Filter.Eq("_id", id));

                    var nvrUpdate = Builders<BsonDocument>.Update.Set("nvrDvr.$[elem]", devDoc);
                    var resultN = usersCol.UpdateMany(nvrFilterMatch, nvrUpdate, options);

                    _logger.LogInformation($"[Mongo] Embedded update result: Cameras({resultC.MatchedCount}/{resultC.ModifiedCount}), Nvrs({resultN.MatchedCount}/{resultN.ModifiedCount})");
                    if (resultC.MatchedCount > 0 || resultN.MatchedCount > 0) updated = true;
                }
                catch (Exception ex) 
                { 
                    _logger.LogError($"[Mongo] Embedded update error: {ex.Message}"); 
                }

                if (!updated)
                {
                    _logger.LogWarning($"[Mongo] Device {id} not found anywhere. Use Add() for new devices.");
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
                try
                {
                    var filters = new List<FilterDefinition<BsonDocument>> { Builders<BsonDocument>.Filter.Eq("_id", id) };
                    if (!string.IsNullOrEmpty(id) && id.Length == 24)
                    {
                        filters.Add(Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(id)));
                    }
                    filter = Builders<BsonDocument>.Filter.Or(filters);
                }
                catch
                {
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

        public async System.Threading.Tasks.Task RunMigrationAsync()
        {
            if (_devices == null) return;
            _logger.LogInformation("[Migration] Starting database migration and deduplication...");
            try
            {
                var usersCol = _devices.Database.GetCollection<BsonDocument>("users");
                var allUsers = await usersCol.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();
                int totalCameras = 0;
                int totalNvrs = 0;
                int mergedCount = 0;

                foreach (var userDoc in allUsers)
                {
                    bool modified = false;
                    var userId = userDoc["_id"].ToString();

                    // Automatic Array Misplacement Cleanup: Move any NVRs stored in 'cameras' array over to 'nvrDvr' array
                    if (userDoc.Contains("cameras") && userDoc["cameras"].IsBsonArray)
                    {
                        var camsArray = userDoc["cameras"].AsBsonArray;
                        var actualCams = new BsonArray();
                        var nvrTargetArray = userDoc.Contains("nvrDvr") && userDoc["nvrDvr"].IsBsonArray 
                            ? userDoc["nvrDvr"].AsBsonArray 
                            : new BsonArray();

                        bool movedAny = false;
                        foreach (var item in camsArray)
                        {
                            if (item.IsBsonDocument)
                            {
                                var doc = item.AsBsonDocument;
                                var t = doc.GetValue("deviceType", doc.GetValue("type", "")).ToString()?.ToLower();
                                int cCount = 0;
                                if (doc.Contains("channelCount")) cCount = doc["channelCount"].ToInt32();
                                else if (doc.Contains("channels")) cCount = doc["channels"].ToInt32();
                                
                                if (t == "nvr" || t == "dvr" || cCount > 1)
                                {
                                    doc["deviceType"] = "nvr";
                                    doc["type"] = "nvr";
                                    nvrTargetArray.Add(doc);
                                    movedAny = true;
                                    modified = true;
                                    continue;
                                }
                            }
                            actualCams.Add(item);
                        }

                        if (movedAny)
                        {
                            userDoc["cameras"] = actualCams;
                            userDoc["nvrDvr"] = nvrTargetArray;
                            _logger.LogInformation($"[Migration] Automatically moved misplaced NVR devices from 'cameras' to 'nvrDvr' array for user {userId}");
                        }
                    }

                    // Automatic Array Misplacement Cleanup 2: Move any cameras stored in 'nvrDvr' array back to 'cameras' array
                    if (userDoc.Contains("nvrDvr") && userDoc["nvrDvr"].IsBsonArray)
                    {
                        var nvrsArray = userDoc["nvrDvr"].AsBsonArray;
                        var actualNvrs = new BsonArray();
                        var cameraTargetArray = userDoc.Contains("cameras") && userDoc["cameras"].IsBsonArray 
                            ? userDoc["cameras"].AsBsonArray 
                            : new BsonArray();

                        bool movedAnyBack = false;
                        foreach (var item in nvrsArray)
                        {
                            if (item.IsBsonDocument)
                            {
                                var doc = item.AsBsonDocument;
                                var t = doc.GetValue("deviceType", doc.GetValue("type", "")).ToString()?.ToLower();
                                var name = doc.GetValue("name", "").ToString()?.ToLower();
                                int cCount = 0;
                                if (doc.Contains("channelCount")) cCount = doc["channelCount"].ToInt32();
                                else if (doc.Contains("channels")) cCount = doc["channels"].ToInt32();

                                if (name == "ptz" || cCount == 1 || t == "camera" || t == "ipc")
                                {
                                    doc["deviceType"] = "camera";
                                    doc["type"] = "camera";
                                    doc["channelCount"] = 1;
                                    if (doc.Contains("channels")) doc["channels"] = 1;
                                    
                                    cameraTargetArray.Add(doc);
                                    movedAnyBack = true;
                                    modified = true;
                                    continue;
                                }
                            }
                            actualNvrs.Add(item);
                        }

                        if (movedAnyBack)
                        {
                            userDoc["nvrDvr"] = actualNvrs;
                            userDoc["cameras"] = cameraTargetArray;
                            _logger.LogInformation($"[Migration] Automatically moved misplaced camera devices from 'nvrDvr' to 'cameras' array for user {userId}");
                        }
                    }

                    // Process both arrays
                    foreach (var arrayName in new[] { "cameras", "nvrDvr" })
                    {
                        if (userDoc.Contains(arrayName) && userDoc[arrayName].IsBsonArray)
                        {
                            var list = userDoc[arrayName].AsBsonArray;
                            var uniqueDevices = new Dictionary<string, (BsonDocument Doc, DateTime Updated)>();
                            var toRemove = new List<int>();

                            for (int i = 0; i < list.Count; i++)
                            {
                                var doc = list[i].AsBsonDocument;
                                var dev = new SavedDevice();
                                MapDocument(doc, dev);

                                // 1. Encryption Migration
                                if (!string.IsNullOrEmpty(dev.Password) && dev.Password == doc.GetValue("password", dev.Password).ToString())
                                {
                                    // Password is plain text (or decryption failed)
                                    // If it's short or doesn't look like base64-aes-gcm, encrypt it
                                    if (dev.Password.Length < 28)
                                    {
                                        doc["password"] = EncryptPassword(dev.Password);
                                        modified = true;
                                    }
                                }

                                // 2. Deduplication Key (IP-only for maximum robustness across port changes)
                                string key = !string.IsNullOrEmpty(dev.CloudId) ? dev.CloudId : dev.IpAddress;
                                if (string.IsNullOrEmpty(key) || key == "0.0.0.0" || key == ":0") key = dev.Id;

                                if (uniqueDevices.TryGetValue(key, out var existing))
                                {
                                    bool devHasChannels = dev.ChannelsList != null && dev.ChannelsList.Count > 0;
                                    var existingDev = new SavedDevice();
                                    MapDocument(existing.Doc, existingDev);
                                    bool existingHasChannels = existingDev.ChannelsList != null && existingDev.ChannelsList.Count > 0;

                                    // Merge Strategy: Priority = Has Channels > Newer Date
                                    if (devHasChannels && !existingHasChannels)
                                    {
                                        uniqueDevices[key] = (doc, dev.UpdatedAt);
                                    }
                                    else if (devHasChannels == existingHasChannels && dev.UpdatedAt > existing.Updated)
                                    {
                                        uniqueDevices[key] = (doc, dev.UpdatedAt);
                                    }
                                    mergedCount++;
                                    modified = true;
                                }
                                else
                                {
                                    uniqueDevices[key] = (doc, dev.UpdatedAt);
                                }
                            }

                            if (modified)
                            {
                                // Rebuild array from unique items
                                var newArray = new BsonArray();
                                foreach (var entry in uniqueDevices.Values)
                                {
                                    // 3. Purge legacy fields during rebuild
                                    var clean = entry.Doc;
                                    clean.Remove("encryptedPassword");
                                    clean.Remove("pwd");
                                    clean.Remove("Password");
                                    clean.Remove("user");
                                    clean.Remove("Username");
                                    clean.Remove("deviceName");
                                    clean.Remove("szSN");
                                    clean.Remove("serialNumber");

                                    // PRESERVE channel lists and counts: DO NOT strip valid channels just because they use default SDK names like 'Camera 01'

                                    newArray.Add(clean);
                                }
                                userDoc[arrayName] = newArray;
                            }

                            if (arrayName == "cameras") totalCameras += list.Count;
                            else totalNvrs += list.Count;
                        }
                    }

                    if (modified)
                    {
                        await usersCol.ReplaceOneAsync(Builders<BsonDocument>.Filter.Eq("_id", userDoc["_id"]), userDoc);
                        _logger.LogInformation($"[Migration] Updated user {userId}. Merged duplicates.");
                    }
                }

                _logger.LogInformation($"[Migration] User migration complete. Checked: {allUsers.Count}, Merged: {mergedCount}");

                // --- PASS 2: Standalone 'tvtnvrs' collection ---
                var tvtnvrsCol = _devices.Database.GetCollection<BsonDocument>("tvtnvrs");
                var allTvtnvrs = await tvtnvrsCol.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();
                var tvtUnique = new Dictionary<string, (BsonDocument Doc, DateTime Updated)>();
                int tvtMerged = 0;

                foreach (var doc in allTvtnvrs)
                {
                    var dev = new SavedDevice();
                    MapDocument(doc, dev);

                    // Encryption Migration
                    if (!string.IsNullOrEmpty(dev.Password) && dev.Password == doc.GetValue("password", dev.Password).ToString())
                    {
                        if (dev.Password.Length < 28)
                        {
                            doc["password"] = EncryptPassword(dev.Password);
                            await tvtnvrsCol.ReplaceOneAsync(Builders<BsonDocument>.Filter.Eq("_id", doc["_id"]), doc);
                        }
                    }

                    string key = !string.IsNullOrEmpty(dev.CloudId) ? dev.CloudId : $"{dev.IpAddress}:{dev.Port}";
                    if (string.IsNullOrEmpty(key) || key == "0.0.0.0:0") key = doc.Contains("_id") ? doc["_id"].ToString() ?? Guid.NewGuid().ToString() : Guid.NewGuid().ToString();

                    if (tvtUnique.TryGetValue(key, out var existing))
                    {
                        // Merge: delete the older one
                        var idToDelete = dev.UpdatedAt > existing.Updated ? existing.Doc["_id"] : doc["_id"];
                        var idToKeep = dev.UpdatedAt > existing.Updated ? doc["_id"] : existing.Doc["_id"];

                        await tvtnvrsCol.DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", idToDelete));
                        if (dev.UpdatedAt > existing.Updated) tvtUnique[key] = (doc, dev.UpdatedAt);

                        tvtMerged++;
                    }
                    else
                    {
                        tvtUnique[key] = (doc, dev.UpdatedAt);
                    }
                }

                _logger.LogInformation($"[Migration] Complete. Users Checked: {allUsers.Count}, User Merged: {mergedCount}, Global Merged: {tvtMerged}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Migration] Fatal error");
            }
        }

        private const string AES_KEY_HEX = "d2849bfe87bb764e8c0e813c164ddb1e8526d41958584df6aeb9cf75d7abb7f2";

        private string EncryptPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return "";
            try
            {
                var key = Convert.FromHexString(AES_KEY_HEX);
                var iv = new byte[12];
                RandomNumberGenerator.Fill(iv);

                var tag = new byte[16];
                var plainText = Encoding.UTF8.GetBytes(password);
                var cipherText = new byte[plainText.Length];

                using var aes = new AesGcm(key, 16);
                aes.Encrypt(iv, plainText, cipherText, tag);

                // Format: [IV (12)] [Tag (16)] [CipherText]
                var fullBuf = new byte[12 + 16 + cipherText.Length];
                Buffer.BlockCopy(iv, 0, fullBuf, 0, 12);
                Buffer.BlockCopy(tag, 0, fullBuf, 12, 16);
                Buffer.BlockCopy(cipherText, 0, fullBuf, 28, cipherText.Length);

                return Convert.ToBase64String(fullBuf);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[Encrypt] Failed: {ex.Message}");
                return password;
            }
        }
    }
}
