using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class DeviceConfigDialog : Window
    {
        public string DeviceName { get; private set; } = string.Empty;
        public string IpAddress { get; private set; } = string.Empty;
        public string Port { get; private set; } = string.Empty;
        public string Username { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string CloudId { get; private set; } = string.Empty;

        public DeviceConfigDialog(string name = "", string ip = "", string port = "", string user = "", string pass = "", string cloudId = "")
        {
            InitializeComponent();
            NameBox.Text = name;
            IpBox.Text = ip;
            PortBox.Text = port;
            UserBox.Text = user;
            PassBox.Password = pass;
            CloudIdBox.Text = cloudId;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Device Name is required.");
                return;
            }
            DeviceName = NameBox.Text;
            IpAddress = IpBox.Text;
            Port = PortBox.Text;
            Username = UserBox.Text;
            Password = PassBox.Password; // Simple for now
            CloudId = CloudIdBox.Text;
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
