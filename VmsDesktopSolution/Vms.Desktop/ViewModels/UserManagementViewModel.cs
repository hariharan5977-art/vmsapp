using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Vms.Desktop.ViewModels
{
    public partial class UserAccountViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _role = "Operator"; // Admin, Operator, Viewer

        [ObservableProperty]
        private DateTime _lastLogin = DateTime.Now;

        [ObservableProperty]
        private bool _isActive = true;

        [ObservableProperty]
        private string _email = string.Empty;
    }

    public partial class UserManagementViewModel : ObservableObject
    {
        public ObservableCollection<UserAccountViewModel> Users { get; } = new();

        public UserManagementViewModel()
        {
            Users.Add(new UserAccountViewModel { Username = "admin", Role = "Admin", Email = "admin@vms.local" });
            Users.Add(new UserAccountViewModel { Username = "operator_01", Role = "Operator", Email = "op1@vms.local" });
            Users.Add(new UserAccountViewModel { Username = "viewer_sec", Role = "Viewer", Email = "sec@vms.local" });
        }

        [RelayCommand]
        public void AddUser()
        {
            var dialog = new Views.Dialogs.AddUserDialog();
            dialog.Owner = System.Windows.Application.Current.MainWindow;
            if (dialog.ShowDialog() == true)
            {
                Users.Add(new UserAccountViewModel 
                { 
                    Username = dialog.Username, 
                    Role = dialog.Role, 
                    Email = dialog.Email 
                });
            }
        }

        [RelayCommand]
        public void DeleteUser(UserAccountViewModel user)
        {
            if (user != null)
            {
                Users.Remove(user);
            }
        }

        [RelayCommand]
        public void EditUser(UserAccountViewModel user)
        {
            // Placeholder for edit logic
        }
    }
}
