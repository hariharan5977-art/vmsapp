using System.Windows;
using Vms.Core.Models;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class AddDeviceDialog : Window
    {
        public DeviceInfo? Result { get; private set; }

        public AddDeviceDialog()
        {
            InitializeComponent();
            Owner = Application.Current.MainWindow;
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
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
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
