using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using Vms.Desktop.Models;
using Vms.Desktop.Services;

namespace Vms.Desktop.ViewModels
{
    public partial class StartupViewModel : ObservableObject
    {
        private readonly AppInitializationService _initService;

        [ObservableProperty] private int _totalProgress;
        [ObservableProperty] private string _currentTaskName = "Initializing...";
        [ObservableProperty] private bool _isReady;
        [ObservableProperty] private bool _isLandingVisible;
        [ObservableProperty] private bool _hasErrors;

        // Dashboard Landing Metrics
        [ObservableProperty] private int _onlineCount = 21;
        [ObservableProperty] private int _offlineCount = 3;
        [ObservableProperty] private int _activeAlarms = 2;
        [ObservableProperty] private string _recordingStatus = "RELIABLE (24/7)";
        [ObservableProperty] private string _workspaceProfile = "DEFAULT MONITORING";
        
        // Storage Metrics
        [ObservableProperty] private string _storageDetails = "6.2 TB / 8.0 TB";
        [ObservableProperty] private int _storageUsagePercent = 77;
        [ObservableProperty] private string _hddStatus = "HEALTHY (RAID-5)";
        
        // Environment Status Strings
        [ObservableProperty] private string _networkStatus = "Detecting...";
        [ObservableProperty] private string _deviceCount = "0";
        [ObservableProperty] private string _streamStatus = "Idle";

        public ObservableCollection<StartupStepModel> InitSteps => _initService.Steps;

        public StartupViewModel()
        {
            _initService = new AppInitializationService();
            _initService.ProgressChanged += (p) => TotalProgress = p;
            _initService.InitializationComplete += () => {
                // Skip the landing summary page and go straight to the dashboard
                IsReady = true;
            };

            RetryCommand = new AsyncRelayCommand(StartInitializationAsync);
            SkipLandingCommand = new RelayCommand(() => _landingCancellationTokenSource.Cancel());
        }

        private System.Threading.CancellationTokenSource _landingCancellationTokenSource = new();
        public ICommand SkipLandingCommand { get; }
        public IAsyncRelayCommand RetryCommand { get; }

        private async Task StartInitializationAsync()
        {
            IsReady = false;
            HasErrors = false;
            TotalProgress = 0;

            // Start the sequence
            await _initService.StartAsync();
            
            // Finalize status cards
            NetworkStatus = "LAN (Optimal)";
            DeviceCount = "24 Connected";
            StreamStatus = "Ready";
        }
    }
}
