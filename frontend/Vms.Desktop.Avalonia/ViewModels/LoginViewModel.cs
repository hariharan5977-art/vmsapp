using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Avalonia.Services;

namespace Vms.Desktop.Avalonia.ViewModels
{
    public partial class LoginViewModel : ViewModelBase
    {
        private readonly WanApiService _api;
        private readonly Action _onLoginSuccess;

        [ObservableProperty]
        private string _serverAddress = "https://vms-wan-gateway.onrender.com";

        [ObservableProperty]
        private string _username = "admin";

        [ObservableProperty]
        private string _password = "";

        [ObservableProperty]
        private bool _isBusy = false;

        [ObservableProperty]
        private string _statusMessage = "";

        [ObservableProperty]
        private bool _isError = false;

        public LoginViewModel(WanApiService api, Action onLoginSuccess)
        {
            _api = api;
            _onLoginSuccess = onLoginSuccess;
        }

        [RelayCommand]
        public async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                StatusMessage = "Please enter both username and password.";
                IsError = true;
                return;
            }

            IsBusy = true;
            IsError = false;
            StatusMessage = "Connecting to COLOR ON VMS Gateway...";

            _api.SetBaseUrl(ServerAddress);
            var (success, msg, _) = await _api.LoginAsync(Username, Password);

            IsBusy = false;
            if (success)
            {
                StatusMessage = "Connected successfully!";
                _onLoginSuccess();
            }
            else
            {
                StatusMessage = msg;
                IsError = true;
            }
        }
    }
}
