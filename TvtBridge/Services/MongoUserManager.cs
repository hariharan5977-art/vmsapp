using MongoDB.Driver;
using MongoDB.Bson;
using TvtBridge.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace TvtBridge.Services
{
    public class MongoUserManager : IUserManager
    {
        private readonly IMongoCollection<SavedUser>? _users;
        private readonly ILogger<MongoUserManager> _logger;
        public const string AdminUserId = "69020ca5e480f349e9c13b3f";

        private readonly string _localUsersPath;
        private bool _mongoAvailable = false;
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, (int Attempts, DateTime LockoutEnd)> _failedLoginTracker = new(StringComparer.OrdinalIgnoreCase);

        public MongoUserManager(IConfiguration configuration, ILogger<MongoUserManager> logger)
        {
            _logger = logger;
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var localUserDir = Path.Combine(localAppData, "TvtBridge");
            Directory.CreateDirectory(localUserDir);
            _localUsersPath = Path.Combine(localUserDir, "local_users.json");

            var connectionString = configuration.GetValue<string>("MongoDB:Uri")
                                 ?? "mongodb://localhost:27017";
            var databaseName = configuration.GetValue<string>("MongoDB:Database") ?? "test";

            try
            {
                var settings = MongoClientSettings.FromConnectionString(connectionString);
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
                settings.ConnectTimeout = TimeSpan.FromSeconds(5);
                var client = new MongoClient(settings);
                var database = client.GetDatabase(databaseName);
                _users = database.GetCollection<SavedUser>("users");
                _mongoAvailable = true;
                _logger.LogInformation($"[Mongo-User] Connected to collection: users");

                _ = System.Threading.Tasks.Task.Run(async () =>
                {
                    try
                    {
                        var indexKeysDefinition = Builders<SavedUser>.IndexKeys.Ascending(u => u.Username);
                        _users.Indexes.CreateOne(new CreateIndexModel<SavedUser>(indexKeysDefinition, new CreateIndexOptions { Unique = true }));
                        _logger.LogInformation("[Mongo-User] Unique Username index initialized.");

                        // Seed default admin if empty
                        if (await _users.CountDocumentsAsync(_ => true) == 0)
                        {
                            var admin = new SavedUser
                            {
                                Username = "admin",
                                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                                DisplayName = "Administrator",
                                Role = "Admin",
                                CreatedAt = DateTime.UtcNow
                            };
                            await _users.InsertOneAsync(admin);
                            _logger.LogInformation("[Mongo-User] Default admin created (admin / admin123)");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"[Mongo-User] Index or Seed failed: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[Mongo-User] MongoDB unavailable, falling back to local file auth");
                _mongoAvailable = false;
            }

            // Ensure local fallback file always exists with a default admin
            EnsureLocalUsersFile();
        }

        private void EnsureLocalUsersFile()
        {
            try
            {
                var localUserDir = Path.GetDirectoryName(_localUsersPath);
                if (!string.IsNullOrEmpty(localUserDir))
                {
                    Directory.CreateDirectory(localUserDir);
                }

                if (!File.Exists(_localUsersPath))
                {
                    var defaultUsers = new List<object>
                    {
                        new {
                            id = AdminUserId,
                            username = "admin",
                            password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                            displayName = "Administrator",
                            role = "Admin"
                        }
                    };
                    File.WriteAllText(_localUsersPath, System.Text.Json.JsonSerializer.Serialize(defaultUsers, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
                    _logger.LogInformation("[Mongo-User] Created local_users.json fallback (admin / admin123)");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[Mongo-User] Could not create local users file: {ex.Message}");
            }
        }

        private SavedUser? GetUserFromLocalFile(string username)
        {
            try
            {
                if (!File.Exists(_localUsersPath)) return null;
                var json = File.ReadAllText(_localUsersPath);
                var docs = System.Text.Json.JsonSerializer.Deserialize<List<System.Text.Json.JsonElement>>(json);
                if (docs == null) return null;
                foreach (var doc in docs)
                {
                    string? uname = doc.TryGetProperty("username", out var u) ? u.GetString() : null;
                    if (string.Equals(uname, username, StringComparison.OrdinalIgnoreCase))
                    {
                        bool isAdmin = string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase);
                        return new SavedUser
                        {
                            Id = isAdmin ? AdminUserId : (doc.TryGetProperty("id", out var id) ? id.GetString() ?? "local" : "local"),
                            Username = uname ?? username,
                            Password = doc.TryGetProperty("password", out var p) ? p.GetString() ?? "" : "",
                            DisplayName = doc.TryGetProperty("displayName", out var dn) ? dn.GetString() ?? username : username,
                            Role = doc.TryGetProperty("role", out var r) ? r.GetString() ?? "Admin" : "Admin"
                        };
                    }
                }
            }
            catch (Exception ex) { _logger.LogWarning($"[Mongo-User] Local file read failed: {ex.Message}"); }
            return null;
        }


        private List<SavedUser> GetAllFromLocalFile()
        {
            var list = new List<SavedUser>();
            try
            {
                if (!File.Exists(_localUsersPath)) return list;
                var json = File.ReadAllText(_localUsersPath);
                var users = System.Text.Json.JsonSerializer.Deserialize<List<SavedUser>>(json, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (users != null) list.AddRange(users);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"[LocalUser] Read failed: {ex.Message}");
            }
            return list;
        }

        private void SaveLocalUsersList(List<SavedUser> users)
        {
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(users, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                string[] savePaths = new[]
                {
                    System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TvtBridge", "local_users.json"),
                    System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ColorOnVms", "local_users.json"),
                    System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VmsEnterprise", "local_users.json"),
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "local_users.json")
                };
                foreach (var p in savePaths)
                {
                    try
                    {
                        var dir = System.IO.Path.GetDirectoryName(p);
                        if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
                        File.WriteAllText(p, json);
                    }
                    catch { }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[LocalUser] Save failed");
            }
        }

        private void SaveUserToLocalFile(SavedUser user)
        {
            try
            {
                var users = GetAllFromLocalFile();
                var existingIndex = users.FindIndex(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase) || (u.Id != null && u.Id == user.Id));
                if (existingIndex >= 0)
                {
                    users[existingIndex] = user;
                }
                else
                {
                    users.Add(user);
                }
                SaveLocalUsersList(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[LocalUser] SaveUserToLocalFile failed");
            }
        }

        private void RemoveUserFromLocalFile(string id)
        {
            try
            {
                var users = GetAllFromLocalFile();
                users.RemoveAll(u => u.Id == id || u.Username.Equals(id, StringComparison.OrdinalIgnoreCase));
                SaveLocalUsersList(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[LocalUser] RemoveUserFromLocalFile failed");
            }
        }

        public List<SavedUser> GetAll()
        {
            var result = new Dictionary<string, SavedUser>(StringComparer.OrdinalIgnoreCase);

            foreach (var u in GetAllFromLocalFile())
            {
                if (!string.IsNullOrEmpty(u.Username))
                    result[u.Username] = u;
            }

            if (_mongoAvailable && _users != null)
            {
                try
                {
                    var dbUsers = _users.Find(_ => true).ToList();
                    foreach (var u in dbUsers)
                    {
                        if (!string.IsNullOrEmpty(u.Username))
                        {
                            if (result.TryGetValue(u.Username, out var localUser) && 
                                (u.AssignedDeviceIds == null || u.AssignedDeviceIds.Count == 0) && 
                                localUser.AssignedDeviceIds != null && localUser.AssignedDeviceIds.Count > 0)
                            {
                                u.AssignedDeviceIds = localUser.AssignedDeviceIds;
                            }
                            result[u.Username] = u;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"[Mongo-User] GetAll from DB failed: {ex.Message}");
                }
            }

            return result.Values.ToList();
        }

        public SavedUser? GetById(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) return null;
                var all = GetAll();
                return all.FirstOrDefault(u => u.Id == id || u.Username.Equals(id, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] GetById({id}) failed"); return null; }
        }

        public SavedUser? GetByUsername(string username)
        {
            try
            {
                if (string.IsNullOrEmpty(username)) return null;

                var all = GetAll();
                return all.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] GetByUsername({username}) failed"); return null; }
        }

        public void Add(SavedUser user)
        {
            if (user == null) return;
            try
            {
                if (string.IsNullOrEmpty(user.Id)) user.Id = ObjectId.GenerateNewId().ToString();

                // Ensure to hash password before inserting if it's not already hashed by BCrypt
                if (!string.IsNullOrEmpty(user.Password) && !user.Password.StartsWith("$2"))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                }

                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;

                if (_mongoAvailable && _users != null)
                {
                    try
                    {
                        _users.InsertOne(user);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"[Mongo-User] InsertOne failed: {ex.Message}");
                    }
                }

                SaveUserToLocalFile(user);
                _logger.LogInformation($"[Mongo-User] Registered & persisted user: {user.Username} ({user.Id})");
            }
            catch (Exception ex) { _logger.LogError(ex, "[Mongo-User] Add failed"); }
        }

        public void Update(string id, SavedUser user)
        {
            if (user == null) return;
            try
            {
                if (!string.IsNullOrEmpty(user.Password) && !user.Password.StartsWith("$2"))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                }

                user.UpdatedAt = DateTime.UtcNow;

                if (_mongoAvailable && _users != null)
                {
                    try
                    {
                        var filter = Builders<SavedUser>.Filter.Or(
                            Builders<SavedUser>.Filter.Eq(u => u.Id, id),
                            Builders<SavedUser>.Filter.Eq(u => u.Username, user.Username)
                        );
                        _users.ReplaceOne(filter, user, new ReplaceOptions { IsUpsert = true });
                    }
                    catch { }
                }

                SaveUserToLocalFile(user);
                _logger.LogInformation($"[Mongo-User] Updated user: {user.Username} ({id})");
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] Update({id}) failed"); }
        }

        public void Remove(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            try
            {
                if (_mongoAvailable && _users != null)
                {
                    try
                    {
                        _users.DeleteOne(u => u.Id == id);
                    }
                    catch { }
                }

                RemoveUserFromLocalFile(id);
                _logger.LogInformation($"[Mongo-User] Removed user with id: {id}");
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] Remove({id}) failed"); }
        }

        public SavedUser? Authenticate(string username, string password)
        {
            try
            {
                _logger.LogInformation($"[Auth] Attempt for user: {username}");

                if (!string.IsNullOrEmpty(username) && _failedLoginTracker.TryGetValue(username, out var lockoutInfo) && lockoutInfo.LockoutEnd > DateTime.UtcNow)
                {
                    int remainingMinutes = (int)Math.Ceiling((lockoutInfo.LockoutEnd - DateTime.UtcNow).TotalMinutes);
                    _logger.LogWarning($"[Auth] Account '{username}' is LOCKED OUT. Remaining: {remainingMinutes} min.");
                    return null;
                }

                SavedUser? user = null;

                // One-shot MongoDB check: Try to find the user in ONE call if mongo is available
                if (_users != null && _mongoAvailable)
                {
                    try
                    {
                        var regexFilter = Builders<SavedUser>.Filter.Regex(u => u.Username,
                                new BsonRegularExpression($"^{Regex.Escape(username)}$", "i"));
                        user = _users.Find(regexFilter).FirstOrDefault();
                        
                        if (user != null)
                        {
                            _logger.LogInformation($"[Auth] MongoDB user found: {user.Username} (ID: {user.Id})");
                        }
                    }
                    catch (Exception ex)
                    {
                        _mongoAvailable = false;
                        _logger.LogWarning($"[Auth] MongoDB timeout: {ex.Message.Split('.')[0]}. Switching to fast-local mode.");
                    }
                }

                // Fallback to local JSON file
                if (user == null)
                {
                    var localUser = GetUserFromLocalFile(username);
                    if (localUser != null)
                    {
                        user = localUser;
                        _logger.LogInformation($"[Auth] Using local file for: {username} (ID: {user.Id})");
                    }
                }

                if (user == null)
                {
                    _logger.LogWarning($"[Auth] User not found: {username}");
                    return null;
                }

                bool passwordValid = false;
                if (user.Password != null && (user.Password.StartsWith("$2a$") || user.Password.StartsWith("$2b$") || user.Password.StartsWith("$2y$")))
                {
                    try { passwordValid = BCrypt.Net.BCrypt.Verify(password, user.Password); }
                    catch (Exception ex) { _logger.LogError($"[Auth] BCrypt error for {username}: {ex.Message}"); }
                }
                else
                {
                    passwordValid = user.Password == password;
                }

                if (passwordValid)
                {
                    _failedLoginTracker.TryRemove(username, out _);
                    _logger.LogInformation($"[Auth] SUCCESS for user: {username} (ID: {user.Id})");
                    return user;
                }
                else
                {
                    _failedLoginTracker.AddOrUpdate(
                        username,
                        _ => (1, DateTime.MinValue),
                        (_, current) =>
                        {
                            int next = current.Attempts + 1;
                            if (next >= 5)
                            {
                                _logger.LogWarning($"[Auth] Account '{username}' LOCKED OUT for 15 minutes after {next} failed attempts.");
                                return (0, DateTime.UtcNow.AddMinutes(15));
                            }
                            return (next, DateTime.MinValue);
                        });
                    _logger.LogWarning($"[Auth] FAILED (Invalid Password) for user: {username}");
                    return null;
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "[Mongo-User] Authentication fatal error"); return null; }
        }

    }
}
