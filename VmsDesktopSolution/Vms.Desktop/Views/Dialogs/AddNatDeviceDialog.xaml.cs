using System;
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
                // ApiService automatically routes to local bridge or WAN gateway
                // with the correct auth headers — no raw HttpClient needed.
                var (success, message) = await ServiceLocator.ApiService.AddNatDeviceAsync(
                    SerialNumber, Username, Password, VerificationCode, OwnerId);

                if (success)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    SetLoading(false, $"Error: {message}");
                    MessageBox.Show(message, "NAT Connection Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                SetLoading(false, $"Connection Error: {ex.Message}");
                MessageBox.Show($"Failed to connect: {ex.Message}");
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
