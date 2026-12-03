using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using Vms.Core.Services;
using Vms.Desktop;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class AddNatDeviceDialog : Window
    {
        public string DeviceName => NameBox.Text;
        public string SerialNumber => SerialNumberBox.Text;
        public string Username => UserBox.Text;
        public string Password => PassBox.Password;
        public string VerificationCode => VerifyCodeBox.Text;
        public string? OwnerId { get; set; }

        public AddNatDeviceDialog()
        {
            InitializeComponent();
            _ = LoadUsersAsync();
        }

        private async System.Threading.Tasks.Task LoadUsersAsync()
        {
            if (ServiceLocator.ApiService == null)
            {
                AssignUserPanel.Visibility = Visibility.Collapsed;
                return;
            }

            try
            {
                var users = await ServiceLocator.ApiService.GetUsersAsync();
                if (users == null || users.Count == 0)
                {
                    AssignUserPanel.Visibility = Visibility.Collapsed;
                    return;
                }

                var items = new System.Collections.Generic.List<object>
                    { new { Username = "— Myself (default) —", Id = (string?)null } };
                foreach (var u in users)
                    items.Add(new { u.Username, u.Id });

                AssignUserCombo.ItemsSource = items;
                AssignUserCombo.DisplayMemberPath = "Username";
                AssignUserCombo.SelectedIndex = 0;
                AssignUserPanel.Visibility = Visibility.Visible;
            }
            catch
            {
                AssignUserPanel.Visibility = Visibility.Collapsed;
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DeviceName) || string.IsNullOrWhiteSpace(SerialNumber))
            {
                MessageBox.Show("Please enter both Device Name and Serial Number.");
                return;
            }

            SetLoading(true, "Connecting to NAT server and verifying device...");

            try
            {
                await ServiceLocator.ApiService.EnsureTokenFreshAsync();
                using var http = new HttpClient { BaseAddress = ServiceLocator.ApiService.GetBaseAddress() };
                if (ServiceLocator.ApiService.IsRemoteMode)
                {
                    http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ServiceLocator.ApiService.AccessToken);
                }
                // Use the admin-selected target user if set, otherwise use self
                string? resolvedOwnerId = OwnerId ?? ServiceLocator.ApiService.CurrentUserId;
                if (AssignUserCombo.SelectedItem != null)
                {
                    dynamic sel = AssignUserCombo.SelectedItem;
                    string? selectedId = sel.Id as string;
                    if (selectedId != null) resolvedOwnerId = selectedId;
                }

                var request = new
                {
                    SerialNumber = SerialNumber,
                    Username = Username,
                    Password = Password,
                    VerificationCode = VerificationCode,
                    OwnerId = resolvedOwnerId
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await http.PostAsync("device/add-nat", content);
                var resultJson = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    DialogResult = true;
                }
                else
                {
                    string error = "Verification failed.";
                    try
                    {
                        var errorDoc = JsonDocument.Parse(resultJson);
                        if (errorDoc.RootElement.TryGetProperty("message", out var msg))
                            error = msg.GetString() ?? error;
                    }
                    catch { }
                    
                    SetLoading(false, $"Error: {error}");
                    MessageBox.Show(error, "NAT Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                SetLoading(false, $"Connection Error: {ex.Message}");
                MessageBox.Show($"Failed to connect to Bridge: {ex.Message}");
            }
        }

        private void SetLoading(bool isLoading, string status)
        {
            AddButton.IsEnabled = !isLoading;
            LoadingProgress.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
            StatusText.Visibility = string.IsNullOrEmpty(status) ? Visibility.Collapsed : Visibility.Visible;
            StatusText.Text = status;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
