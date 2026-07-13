using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vms.Desktop.Services;

namespace Vms.Desktop.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IAuthenticationService _authService;
        private readonly SettingsService _settings;

        [ObservableProperty] private string _username = "admin";
        [ObservableProperty] private string _password = "admin123";
        [ObservableProperty] private string _serverAddress = "vms-alb-106034903.ap-south-1.elb.amazonaws.com";
        [ObservableProperty] private bool _isRememberMeChecked;
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _errorMessage = string.Empty;
        [ObservableProperty] private bool _isSplashVisible = true;
        [ObservableProperty] private bool _isLoginBoxVisible = false;
        [ObservableProperty] private bool _isLogoToggled = true; // Starts in "OFF" position

        // Action to call when we need to close the window
        public Action? RequestClose { get; set; }

        public event Action<Vms.Desktop.Models.SavedUser, ApiService>? OnLoginSuccess;

        public LoginViewModel()
        {
            _authService = new BridgeAuthenticationService();
            _settings = SettingsService.Instance;

            LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync);
            ToggleLogoCommand = new RelayCommand<object>(OnToggleLogo);
            
            // Start the sequence (Branding phase only)
            _ = InitializeStartupSequenceAsync();
        }

        private void OnToggleLogo(object? param)
        {
            // The boolean is already flipped by the Two-Way binding from LoginLogoToggle
            // Reaction logic: OFF (Left) shows form, ON (Right) shows splash
            if (!IsLogoToggled)
            {
                IsSplashVisible = false;
                IsLoginBoxVisible = true;
            }
            else
            {
                IsSplashVisible = true;
                IsLoginBoxVisible = false;
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand ToggleLogoCommand { get; }

        private async Task InitializeStartupSequenceAsync()
        {
            // 1. Load context from settings
            LoadSavedContext();

            // 2. Just branding hold - User will toggle to continue
            await Task.Delay(1000);
        }

        private async Task ExecuteLoginAsync()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Please enter all credentials";
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                var (user, error) = await _authService.LoginAsync(Username, Password, ServerAddress);

                if (user != null)
                {
                    // Update persistence
                    UpdateSettings();

                    // Get the authenticated ApiService if available, otherwise fallback to a new one
                    ApiService apiService = (_authService is BridgeAuthenticationService bas && bas.AuthenticatedApi != null)
                        ? bas.AuthenticatedApi
                        : new ApiService(ServerAddress);

                    // Notify main controller via event (Thread safe)
                    Application.Current.Dispatcher.Invoke(() => {
                        OnLoginSuccess?.Invoke(user, apiService);
                    });
                }
                else
                {
                    ErrorMessage = error ?? "Invalid username or password";
                }
            }
            catch (Exception)
            {
                ErrorMessage = "Could not connect to VMS server";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void LoadSavedContext()
        {
            Username = _settings.Current.LastUsername;
            IsRememberMeChecked = _settings.Current.RememberMe;
            
            string savedServer = _settings.Current.LastServer;
            if (string.IsNullOrWhiteSpace(savedServer))
            {
                ServerAddress = "vms-alb-106034903.ap-south-1.elb.amazonaws.com";
            }
            else
            {
                ServerAddress = savedServer;
            }
        }

        private void UpdateSettings()
        {
            if (IsRememberMeChecked)
            {
                _settings.Current.LastUsername = Username;
                _settings.Current.LastServer = ServerAddress;
            }
            else
            {
                _settings.Current.LastUsername = string.Empty;
            }

            _settings.Current.RememberMe = IsRememberMeChecked;
            _settings.Save();
        }
    }
}
