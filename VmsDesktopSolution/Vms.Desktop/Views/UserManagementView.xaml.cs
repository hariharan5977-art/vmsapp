using System;
using System.Windows;
using System.Windows.Controls;
using Vms.Desktop.ViewModels;

namespace Vms.Desktop.Views
{
    public partial class UserManagementView : System.Windows.Controls.UserControl
    {
        public UserManagementView()
        {
            InitializeComponent();

            this.DataContextChanged += (s, e) =>
            {
                if (DataContext is UserManagementViewModel vm)
                {
                    vm.PropertyChanged += (ps, pe) =>
                    {
                        if (pe.PropertyName == nameof(UserManagementViewModel.ShowPassword) && !vm.ShowPassword)
                        {
                            FormPasswordBox.Password = vm.FormPassword;
                        }
                        else if (pe.PropertyName == nameof(UserManagementViewModel.ShowConfirmPassword) && !vm.ShowConfirmPassword)
                        {
                            FormConfirmPasswordBox.Password = vm.FormConfirmPassword;
                        }
                        else if (pe.PropertyName == nameof(UserManagementViewModel.IsModalOpen) && vm.IsModalOpen)
                        {
                            FormPasswordBox.Password = string.Empty;
                            FormConfirmPasswordBox.Password = string.Empty;
                        }
                    };
                }
            };

            FormPasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is UserManagementViewModel vm && !vm.ShowPassword)
                {
                    vm.FormPassword = FormPasswordBox.Password;
                }
            };

            FormConfirmPasswordBox.PasswordChanged += (s, e) =>
            {
                if (DataContext is UserManagementViewModel vm && !vm.ShowConfirmPassword)
                {
                    vm.FormConfirmPassword = FormConfirmPasswordBox.Password;
                }
            };
        }
    }
}
