using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using Vms.Core.Services;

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
                using var http = new HttpClient { BaseAddress = ServiceLocator.ApiService.GetBaseAddress() };
                if (ServiceLocator.ApiService.IsRemoteMode)
                {
                    http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ServiceLocator.ApiService.AccessToken);
                }
                var request = new
                {
                    SerialNumber = SerialNumber,
                    Username = Username,
                    Password = Password,
                    VerificationCode = VerificationCode,
                    OwnerId = OwnerId
                };

                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await http.PostAsync("device/add-nat", content);
                var resultJson = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    DialogResult = true;
                    Close();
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
            Close();
        }
    }
}
