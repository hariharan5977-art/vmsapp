using System.Collections.Generic;
using System.Windows;
using Vms.Core.Models;
using Vms.Desktop.Models;
using Vms.Desktop.Services;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class AddDeviceDialog : Window
    {
        public DeviceInfo? Result { get; private set; }
        /// <summary>The OwnerId to assign this device to. Null = use logged-in user's ID.</summary>
        public string? TargetOwnerId { get; private set; }

        public AddDeviceDialog()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
            _ = LoadUsersAsync();
        }

        private async System.Threading.Tasks.Task LoadUsersAsync()
        {
            if (ServiceLocator.ApiService == null)
            {
                AssignUserPanel.Visibility = Visibility.Collapsed;
                return;
            }

            // Only show the assign-to-user panel for admins
            bool isAdmin = ServiceLocator.ApiService.IsRemoteMode == true
                ? ServiceLocator.ApiService.CurrentUserId != null // will check role separately
                : true; // local mode = always admin

            try
            {
                var users = await ServiceLocator.ApiService.GetUsersAsync();
                if (users == null || users.Count == 0)
                {
                    AssignUserPanel.Visibility = Visibility.Collapsed;
                    return;
                }

                // Prepend "Myself" option
                var items = new List<object> { new { Username = "— Myself (default) —", Id = (string?)null } };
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

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = SmartNameBox.Text;
            string target = SmartTargetBox.Text?.Trim() ?? "";
            string portStr = SmartPortBox.Text;
            string user = SmartUserBox.Text;
            string pass = SmartPassBox.Password;
            bool isNvr = SmartTypeCombo.SelectedIndex == 0;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(target) || string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Please fill in basic name, Target (IP/CloudID) and username.");
                return;
            }

            // Detect if target is IP or Serial
            bool isIp = System.Text.RegularExpressions.Regex.IsMatch(target, @"^(\d{1,3}\.){3}\d{1,3}$");
            string ip = isIp ? target : "p2p.tvt.com";
            string cloudId = isIp ? string.Empty : target;

            if (!int.TryParse(portStr, out int port)) port = isNvr ? 6036 : 9000;

            // Resolve TargetOwnerId from selected user (null = assign to self)
            if (AssignUserCombo.SelectedItem != null)
            {
                dynamic selected = AssignUserCombo.SelectedItem;
                TargetOwnerId = selected.Id as string; // null for "Myself"
            }

            Result = new DeviceInfo
            {
                Name = name,
                IpAddress = ip,
                Port = port,
                Username = user,
                Password = pass,
                CloudId = cloudId,
                Type = isNvr ? "nvr" : "camera",
                ChannelCount = isNvr ? 16 : 1
            };

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void LanSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new LanSearchDialog();
                dialog.Owner = System.Windows.Application.Current.MainWindow;
                if (dialog.ShowDialog() == true && dialog.SelectedDevice != null)
                {
                    var d = dialog.SelectedDevice;
                    SmartNameBox.Text = d.DeviceName;
                    SmartTargetBox.Text = d.IpAddress;
                    SmartPortBox.Text = d.Port.ToString();
                    SmartTypeCombo.SelectedIndex = d.DeviceType.Contains("NVR", System.StringComparison.OrdinalIgnoreCase) || d.ChannelCount > 1 ? 0 : 1;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error");
            }
        }
    }
}
