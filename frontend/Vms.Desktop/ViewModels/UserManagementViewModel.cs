using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Vms.Desktop.Services;
using Vms.Desktop.Models;

namespace Vms.Desktop.ViewModels
{
    public partial class UserDeviceAssignmentItem : ObservableObject
    {
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceType { get; set; } = "NVR"; // "NVR" or "CAMERA"
        public string IpAddress { get; set; } = string.Empty;
        public string CloudId { get; set; } = string.Empty;
        public int ChannelsCount { get; set; } = 1;

        [ObservableProperty]
        private bool _isSelected;

        public string TypeIcon => DeviceType.ToUpper() == "NVR" ? "📼" : "📷";
        public string ConnectionInfo => !string.IsNullOrEmpty(CloudId) ? $"SN: {CloudId}" : $"{IpAddress}";
        public string ChannelsSummary => DeviceType.ToUpper() == "NVR" ? $"{ChannelsCount} Ch" : "1 Ch";
    }

    public partial class UserAccountViewModel : ObservableObject
    {
        public string Id { get; set; } = string.Empty;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _role = "Viewer"; // Admin, Operator, Viewer

        [ObservableProperty]
        private DateTime _lastLogin = DateTime.Now;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private List<string> _assignedDeviceIds = new();

        [ObservableProperty]
        private string _assignedDevicesSummary = "0 Devices";

        public string RoleBadgeColor => Role.ToLower() switch
        {
            "admin" => "#8B5CF6",    // Purple
            "operator" => "#3B82F6", // Blue
            _ => "#10B981"           // Green (Viewer)
        };

        public string RoleIcon => Role.ToLower() switch
        {
            "admin" => "👑",
            "operator" => "🛡️",
            _ => "👁️"
        };

        public void UpdateSummary(List<BridgeDeviceDto> allDevices)
        {
            if (Role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                AssignedDevicesSummary = "👑 Full System (All Devices)";
                return;
            }

            if (AssignedDeviceIds == null || AssignedDeviceIds.Count == 0)
            {
                AssignedDevicesSummary = "0 Devices Assigned";
                return;
            }

            var matchedUniqueDevices = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int nvrCount = 0;
            int camCount = 0;

            foreach (var id in AssignedDeviceIds)
            {
                var dev = allDevices?.FirstOrDefault(d => 
                    d.Id.Equals(id, StringComparison.OrdinalIgnoreCase) || 
                    (!string.IsNullOrEmpty(d.IpAddress) && d.IpAddress.Equals(id, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(d.CloudId) && d.CloudId.Equals(id, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(d.Name) && d.Name.Equals(id, StringComparison.OrdinalIgnoreCase)));

                if (dev != null)
                {
                    if (matchedUniqueDevices.Add(dev.Id))
                    {
                        if (dev.Channels > 1) nvrCount++;
                        else camCount++;
                    }
                }
                else
                {
                    if (matchedUniqueDevices.Add(id))
                    {
                        if (id.Contains("NVR", StringComparison.OrdinalIgnoreCase)) nvrCount++;
                        else camCount++;
                    }
                }
            }

            int totalUnique = nvrCount + camCount;
            if (totalUnique == 0)
            {
                AssignedDevicesSummary = "0 Devices Assigned";
            }
            else if (nvrCount > 0 && camCount > 0)
            {
                AssignedDevicesSummary = $"{nvrCount} NVR(s), {camCount} Cam(s) ({totalUnique} Total)";
            }
            else if (nvrCount > 0)
            {
                AssignedDevicesSummary = $"{nvrCount} NVR(s) Assigned";
            }
            else
            {
                AssignedDevicesSummary = $"{camCount} IP Camera(s) Assigned";
            }
        }
    }

    public partial class UserManagementViewModel : ObservableObject
    {
        public ObservableCollection<UserAccountViewModel> Users { get; } = new();
        public ObservableCollection<UserDeviceAssignmentItem> AvailableDevices { get; } = new();

        private List<BridgeDeviceDto> _cachedDevices = new();

        public int AdminCount => Users.Count(u => string.Equals(u.Role, "Admin", StringComparison.OrdinalIgnoreCase));
        public int OperatorCount => Users.Count(u => string.Equals(u.Role, "Operator", StringComparison.OrdinalIgnoreCase));
        public int ViewerCount => Users.Count(u => string.Equals(u.Role, "Viewer", StringComparison.OrdinalIgnoreCase));

        public List<string> RoleOptions { get; } = new() { "Admin", "Operator", "Viewer" };

        public UserManagementViewModel()
        {
            Users.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(AdminCount));
                OnPropertyChanged(nameof(OperatorCount));
                OnPropertyChanged(nameof(ViewerCount));
            };
        }

        /// <summary>Called by SuperVmsMainViewModel after login or navigation to populate from real API.</summary>
        public async Task LoadUsersAsync()
        {
            try
            {
                // 1. Fetch available devices first for assignment display
                try
                {
                    var devices = await ServiceLocator.ApiService.GetDevicesAsync("all");
                    _cachedDevices = devices ?? new List<BridgeDeviceDto>();
                }
                catch { }

                // 2. Fetch all users
                var users = await ServiceLocator.ApiService.GetUsersAsync();
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    Users.Clear();
                    if (users != null)
                    {
                        foreach (var u in users)
                        {
                            var assigned = u.AssignedDeviceIds != null ? new List<string>(u.AssignedDeviceIds) : new List<string>();
                            if (assigned.Count == 0)
                            {
                                string[] searchPaths = new[]
                                {
                                    System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TvtBridge", "local_users.json"),
                                    System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ColorOnVms", "local_users.json"),
                                    System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VmsEnterprise", "local_users.json"),
                                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "local_users.json")
                                };
                                foreach (var p in searchPaths)
                                {
                                    if (System.IO.File.Exists(p))
                                    {
                                        try
                                        {
                                            var json = System.IO.File.ReadAllText(p);
                                            var opts = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                                            var localList = System.Text.Json.JsonSerializer.Deserialize<List<SavedUser>>(json, opts);
                                            var match = localList?.FirstOrDefault(x => x.Id == u.Id || x.Username.Equals(u.Username, StringComparison.OrdinalIgnoreCase));
                                            if (match?.AssignedDeviceIds != null && match.AssignedDeviceIds.Count > 0)
                                            {
                                                assigned = match.AssignedDeviceIds;
                                                break;
                                            }
                                        }
                                        catch { }
                                    }
                                }
                            }

                            var userVm = new UserAccountViewModel
                            {
                                Id                 = u.Id,
                                Username           = u.Username,
                                Role               = string.IsNullOrEmpty(u.Role) ? "Viewer" : u.Role,
                                Email              = u.DisplayName,
                                AssignedDeviceIds  = assigned
                            };
                            userVm.UpdateSummary(_cachedDevices);
                            Users.Add(userVm);
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[UserManagement] LoadUsersAsync failed: {ex.Message}");
            }
        }

        // ═══════════════════════════════════════════════════════════════
        // Modal State (Add / Edit User)
        // ═══════════════════════════════════════════════════════════════

        [ObservableProperty]
        private bool _isModalOpen;

        [ObservableProperty]
        private bool _isEditMode;

        [ObservableProperty]
        private string _modalTitle = "Add New User";

        [ObservableProperty]
        private string _editingUserId = string.Empty;

        [ObservableProperty]
        private string _formUsername = string.Empty;

        [ObservableProperty]
        private string _formDisplayName = string.Empty;

        [ObservableProperty]
        private string _formPassword = string.Empty;

        [ObservableProperty]
        private string _formConfirmPassword = string.Empty;

        [ObservableProperty]
        private bool _showPassword;

        [ObservableProperty]
        private bool _showConfirmPassword;

        [ObservableProperty]
        private string _formRole = "Operator";

        public bool IsAdminRole => string.Equals(FormRole, "Admin", StringComparison.OrdinalIgnoreCase);

        partial void OnFormRoleChanged(string value)
        {
            OnPropertyChanged(nameof(IsAdminRole));
        }

        private void RefreshAvailableDevicesChecklist(List<string>? preselectedIds = null)
        {
            AvailableDevices.Clear();
            var preselectedSet = new HashSet<string>(preselectedIds ?? new List<string>());

            foreach (var dev in _cachedDevices)
            {
                bool isNvr = dev.Channels > 1;
                AvailableDevices.Add(new UserDeviceAssignmentItem
                {
                    DeviceId      = dev.Id,
                    DeviceName    = !string.IsNullOrEmpty(dev.Name) ? dev.Name : (!string.IsNullOrEmpty(dev.IpAddress) ? dev.IpAddress : "Device"),
                    DeviceType    = isNvr ? "NVR" : "CAMERA",
                    IpAddress     = dev.IpAddress,
                    ChannelsCount = dev.Channels > 0 ? dev.Channels : 1,
                    IsSelected    = preselectedSet.Contains(dev.Id) || (!string.IsNullOrEmpty(dev.IpAddress) && preselectedSet.Contains(dev.IpAddress))
                });
            }
        }

        [RelayCommand]
        public void ToggleShowPassword()
        {
            ShowPassword = !ShowPassword;
        }

        [RelayCommand]
        public void ToggleShowConfirmPassword()
        {
            ShowConfirmPassword = !ShowConfirmPassword;
        }

        [RelayCommand]
        public void SelectAllDevices()
        {
            foreach (var dev in AvailableDevices) dev.IsSelected = true;
        }

        [RelayCommand]
        public void ClearAllDevices()
        {
            foreach (var dev in AvailableDevices) dev.IsSelected = false;
        }

        [RelayCommand]
        public void AddUser()
        {
            IsEditMode = false;
            ModalTitle = "Add New User";
            EditingUserId = string.Empty;
            FormUsername = string.Empty;
            FormDisplayName = string.Empty;
            FormPassword = string.Empty;
            FormConfirmPassword = string.Empty;
            ShowPassword = false;
            ShowConfirmPassword = false;
            FormRole = "Operator";

            RefreshAvailableDevicesChecklist();
            IsModalOpen = true;
        }

        [RelayCommand]
        public void EditUser(UserAccountViewModel user)
        {
            if (user == null) return;

            IsEditMode = true;
            ModalTitle = $"Edit User: {user.Username}";
            EditingUserId = user.Id;
            FormUsername = user.Username;
            FormDisplayName = user.Email;
            FormPassword = string.Empty;
            FormConfirmPassword = string.Empty;
            ShowPassword = false;
            ShowConfirmPassword = false;
            FormRole = user.Role;

            RefreshAvailableDevicesChecklist(user.AssignedDeviceIds);
            IsModalOpen = true;
        }

        [RelayCommand]
        public void CancelModal()
        {
            IsModalOpen = false;
        }

        [RelayCommand]
        public async Task ConfirmSaveUser()
        {
            if (string.IsNullOrWhiteSpace(FormUsername))
            {
                MessageBox.Show("Please enter a username.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsEditMode && string.IsNullOrEmpty(FormPassword))
            {
                MessageBox.Show("Please enter a password for the new user.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(FormPassword) && FormPassword != FormConfirmPassword)
            {
                MessageBox.Show("Passwords do not match. Please verify your confirm password.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Gather selected device IDs
            var selectedDeviceIds = AvailableDevices.Where(d => d.IsSelected).Select(d => d.DeviceId).ToList();

            try
            {
                if (IsEditMode)
                {
                    // Update existing user
                    var userToUpdate = new SavedUser
                    {
                        Id                = EditingUserId,
                        Username          = FormUsername,
                        DisplayName       = string.IsNullOrWhiteSpace(FormDisplayName) ? FormUsername : FormDisplayName,
                        Role              = FormRole,
                        Password          = !string.IsNullOrEmpty(FormPassword) ? FormPassword : null,
                        AssignedDeviceIds = selectedDeviceIds
                    };

                    var updated = await ServiceLocator.ApiService.UpdateUserAsync(userToUpdate);
                    if (updated != null)
                    {
                        var existingVm = Users.FirstOrDefault(u => u.Id == EditingUserId || u.Username.Equals(FormUsername, StringComparison.OrdinalIgnoreCase));
                        if (existingVm != null)
                        {
                            existingVm.Username = updated.Username;
                            existingVm.Email = updated.DisplayName;
                            existingVm.Role = updated.Role;
                            existingVm.AssignedDeviceIds = updated.AssignedDeviceIds ?? selectedDeviceIds;
                            existingVm.UpdateSummary(_cachedDevices);
                        }
                        SyncToLocalUsersFile();
                        IsModalOpen = false;
                        MessageBox.Show($"User '{FormUsername}' updated successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to update user.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
                else
                {
                    // Create new user
                    var newUser = await ServiceLocator.ApiService.RegisterUser(
                        FormUsername, FormPassword, 
                        string.IsNullOrWhiteSpace(FormDisplayName) ? FormUsername : FormDisplayName, 
                        FormRole, 
                        selectedDeviceIds);

                    if (newUser != null)
                    {
                        var newVm = new UserAccountViewModel
                        {
                            Id                = newUser.Id,
                            Username          = newUser.Username,
                            Role              = newUser.Role,
                            Email             = newUser.DisplayName,
                            AssignedDeviceIds = newUser.AssignedDeviceIds ?? selectedDeviceIds
                        };
                        newVm.UpdateSummary(_cachedDevices);
                        Users.Add(newVm);
                        SyncToLocalUsersFile();
                        IsModalOpen = false;
                        MessageBox.Show($"User '{FormUsername}' created successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to create user. Username may already exist or you lack Admin privileges.",
                            "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving user: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        public async Task DeleteUser(UserAccountViewModel user)
        {
            if (user == null) return;

            var confirm = MessageBox.Show(
                $"Delete user '{user.Username}'? This cannot be undone.",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                var success = await ServiceLocator.ApiService.DeleteUserAsync(user.Id);
                if (success)
                {
                    Users.Remove(user);
                    SyncToLocalUsersFile();
                }
                else
                    MessageBox.Show("Failed to delete user.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void SyncToLocalUsersFile()
        {
            try
            {
                var list = Users.Select(u => new SavedUser
                {
                    Id = u.Id,
                    Username = u.Username,
                    DisplayName = u.Email,
                    Role = u.Role,
                    AssignedDeviceIds = u.AssignedDeviceIds ?? new List<string>()
                }).ToList();

                var json = System.Text.Json.JsonSerializer.Serialize(list, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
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
                        System.IO.File.WriteAllText(p, json);
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}
