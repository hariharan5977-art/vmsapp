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

        [ObservableProperty] private string _username = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _confirmPassword = string.Empty;
        [ObservableProperty] private bool _showPassword;
        [ObservableProperty] private bool _showConfirmPassword;
        [ObservableProperty] private string _serverAddress = "vms-wan-gateway.onrender.com";
        [ObservableProperty] private bool _isRememberMeChecked;
        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _errorMessage = string.Empty;
        [ObservableProperty] private bool _isSplashVisible = true;
        [ObservableProperty] private bool _isLoginBoxVisible = false;
        [ObservableProperty] private bool _isLogoToggled = true; // Starts in "OFF" position
        [ObservableProperty] private bool _isRegisterMode = false;
        [ObservableProperty] private string _selectedRole = "Viewer";

        public string[] AvailableRoles { get; } = { "Admin", "Operator", "Viewer" };

        // Action to call when we need to close the window
        public Action? RequestClose { get; set; }

        public event Action<Vms.Desktop.Models.SavedUser, ApiService>? OnLoginSuccess;

        public LoginViewModel()
        {
            _authService = new BridgeAuthenticationService();
            _settings = SettingsService.Instance;

            LoginCommand = new AsyncRelayCommand(ExecuteLoginAsync);
            ToggleLogoCommand = new RelayCommand<object>(OnToggleLogo);
            ToggleRegisterModeCommand = new RelayCommand(OnToggleRegisterMode);
            RegisterCommand = new AsyncRelayCommand(ExecuteRegisterAsync);
            
            // Start the sequence (Branding phase only)
            _ = InitializeStartupSequenceAsync();
        }

        [RelayCommand]
        private void ToggleShowPassword()
        {
            ShowPassword = !ShowPassword;
        }

        [RelayCommand]
        private void ToggleShowConfirmPassword()
        {
            ShowConfirmPassword = !ShowConfirmPassword;
        }

        private void OnToggleRegisterMode()
        {
            IsRegisterMode = !IsRegisterMode;
            ErrorMessage = string.Empty;
            ConfirmPassword = string.Empty;
            ShowPassword = false;
            ShowConfirmPassword = false;
            SelectedRole = "Viewer";
        }

        private async Task ExecuteRegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                ErrorMessage = "Please enter all fields";
                return;
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Passwords do not match";
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            try
            {
                bool isLocalhost = string.IsNullOrEmpty(ServerAddress) || 
                                   ServerAddress.Equals("localhost", StringComparison.OrdinalIgnoreCase) || 
                                   ServerAddress.Equals("127.0.0.1") || 
                                   ServerAddress.Equals("::1");

                var api = isLocalhost ? new ApiService("localhost") : new ApiService(ServerAddress);
                var registeredUser = await api.RegisterUser(Username, Password, Username, SelectedRole);
                if (registeredUser != null)
                {
                    ErrorMessage = "Registration successful! Please log in.";
                    IsRegisterMode = false;
                    ConfirmPassword = string.Empty;
                    ShowPassword = false;
                    ShowConfirmPassword = false;
                }
                else
                {
                    ErrorMessage = "Registration failed. Username may already exist.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Registration error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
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
        public ICommand ToggleRegisterModeCommand { get; }
        public ICommand RegisterCommand { get; }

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
            if (string.IsNullOrWhiteSpace(savedServer) || savedServer.Contains("amazonaws.com"))
            {
                ServerAddress = "vms-wan-gateway.onrender.com";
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
