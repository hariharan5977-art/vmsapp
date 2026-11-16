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
            
            this.DataContextChanged += (s, e) =>
            {
                if (DataContext is LoginViewModel vm)
                {
                    vm.PropertyChanged += (ps, pe) =>
                    {
                        if (pe.PropertyName == nameof(LoginViewModel.ShowPassword) && !vm.ShowPassword)
                        {
                            PasswordInput.Password = vm.Password;
                        }
                        else if (pe.PropertyName == nameof(LoginViewModel.ShowConfirmPassword) && !vm.ShowConfirmPassword)
                        {
                            ConfirmPasswordInput.Password = vm.ConfirmPassword;
                        }
                        else if (pe.PropertyName == nameof(LoginViewModel.IsRegisterMode) && !vm.IsRegisterMode)
                        {
                            PasswordInput.Password = vm.Password;
                            ConfirmPasswordInput.Password = string.Empty;
                        }
                    };
                }
            };

            PasswordInput.PasswordChanged += (s, e) => {
                if (DataContext is LoginViewModel vm && !vm.ShowPassword)
                {
                    vm.Password = PasswordInput.Password;
                }
            };

            ConfirmPasswordInput.PasswordChanged += (s, e) => {
                if (DataContext is LoginViewModel vm && !vm.ShowConfirmPassword)
                {
                    vm.ConfirmPassword = ConfirmPasswordInput.Password;
                }
            };
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
