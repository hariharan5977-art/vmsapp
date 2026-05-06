using System.Windows;
using System.Windows.Controls;
using Vms.Desktop.ViewModels;

namespace Vms.Desktop.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
            
            // Sync PasswordBox manually (Security Best Practice for WPF)
            PasswordInput.PasswordChanged += (s, e) => {
                if (DataContext is LoginViewModel vm)
                {
                    vm.Password = PasswordInput.Password;
                }
            };
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
