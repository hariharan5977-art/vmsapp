using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class AddUserDialog : Window
    {
        public string Username { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string Role { get; private set; } = "Operator";

        public AddUserDialog()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameBox.Text))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }
            Username = UsernameBox.Text;
            Password = PasswordBox.Password;
            Role = (RoleBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "Operator";
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
