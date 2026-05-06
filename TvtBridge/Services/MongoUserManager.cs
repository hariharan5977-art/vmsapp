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


        public List<SavedUser> GetAll()
        {
            try { return _users?.Find(_ => true).ToList() ?? new List<SavedUser>(); }
            catch (Exception ex) { _logger.LogError(ex, "[Mongo-User] GetAll failed"); return new List<SavedUser>(); }
        }

        public SavedUser? GetById(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id)) return null;
                return _users?.Find(u => u.Id == id).FirstOrDefault();
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] GetById({id}) failed"); return null; }
        }

        public SavedUser? GetByUsername(string username)
        {
            try
            {
                if (string.IsNullOrEmpty(username)) return null;

                // Try MongoDB first if available
                if (_mongoAvailable && _users != null)
                {
                    try
                    {
                        var exactFilter = Builders<SavedUser>.Filter.Eq(u => u.Username, username);
                        var user = _users.Find(exactFilter).FirstOrDefault();
                        if (user != null) return user;

                        var regexFilter = Builders<SavedUser>.Filter.Regex(u => u.Username,
                            new BsonRegularExpression($"^{Regex.Escape(username)}$", "i"));
                        return _users.Find(regexFilter).FirstOrDefault();
                    }
                    catch { /* fall through to local file */ }
                }

                // Fallback to local JSON file
                return GetUserFromLocalFile(username);
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] GetByUsername({username}) failed"); return null; }
        }

        public void Add(SavedUser user)
        {
            if (user == null || _users == null) return;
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
                _users.InsertOne(user);
                _logger.LogInformation($"[Mongo-User] Registered new user: {user.Username}");
            }
            catch (Exception ex) { _logger.LogError(ex, "[Mongo-User] Add failed"); }
        }

        public void Update(string id, SavedUser user)
        {
            if (user == null || _users == null) return;
            try
            {
                // Ensure to hash password before updating if it's changed and not already hashed
                if (!string.IsNullOrEmpty(user.Password) && !user.Password.StartsWith("$2"))
                {
                    user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                }

                user.UpdatedAt = DateTime.UtcNow;
                _users.ReplaceOne(u => u.Id == id, user, new ReplaceOptions { IsUpsert = false });
                _logger.LogInformation($"[Mongo-User] Updated user: {user.Username} ({id})");
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] Update({id}) failed"); }
        }

        public void Remove(string id)
        {
            if (_users == null) return;
            try
            {
                _users.DeleteOne(u => u.Id == id);
                _logger.LogInformation($"[Mongo-User] Removed user with id: {id}");
            }
            catch (Exception ex) { _logger.LogError(ex, $"[Mongo-User] Remove({id}) failed"); }
        }

        public SavedUser? Authenticate(string username, string password)
        {
            try
            {
                _logger.LogInformation($"[Auth] Attempt for user: {username}");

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
                    _logger.LogInformation($"[Auth] SUCCESS for user: {username} (ID: {user.Id})");
                    return user;
                }
                else
                {
                    _logger.LogWarning($"[Auth] FAILED (Invalid Password) for user: {username}");
                    return null;
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "[Mongo-User] Authentication fatal error"); return null; }
        }

    }
}
