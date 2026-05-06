using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using TvtVms.App.ViewModels;
using TvtVms.App.Views;
using TvtVms.Core;
using TvtVms.Core.Sdk;
using TvtVms.Core.Sdk.Adapters;
using TvtVms.Video;
using TvtVms.Video.Decoders;
using TvtVms.Video.Renderers;

// ─────────────────────────────────────────────────────────────────
//  App.xaml.cs  —  DI container, startup, navigation, UI thread helper
// ─────────────────────────────────────────────────────────────────

namespace TvtVms.App
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; } = null!;

        // ── DI Registration ───────────────────────────────────────

        private static IServiceProvider BuildServices()
        {
            var sc = new ServiceCollection();

            // ── SDK Adapters  (implement these against DevSdkByCS.dll)
            sc.AddSingleton<ITvtSdkClient,   TvtSdkClientAdapter>();
            sc.AddSingleton<ITvtSdkLive,     TvtSdkLiveAdapter>();
            sc.AddSingleton<ITvtSdkPlayback, TvtSdkPlaybackAdapter>();
            sc.AddSingleton<ITvtSdkEvents,   TvtSdkEventsAdapter>();
            sc.AddSingleton<ITvtSdkTalk,     TvtSdkTalkAdapter>();
            sc.AddSingleton<ITvtSdkDiscovery, TvtSdkDiscoveryAdapter>();

            // ── Core services
            sc.AddSingleton<DeviceSessionManager>();
            sc.AddSingleton<LiveEngine>();
            sc.AddSingleton<PlaybackEngine>();
            sc.AddSingleton<MotionService>();
            sc.AddSingleton<TalkService>();

            // ── Video: one decoder + renderer per playback view
            //    Live tiles get their own via factory below
            sc.AddTransient<IVideoDecoder,  MediaFoundationDecoder>();
            sc.AddTransient<IVideoRenderer, D3D11RendererWpf>();

            // ── ViewModels
            sc.AddSingleton<NotificationsViewModel>();
            sc.AddSingleton<PlaybackViewModel>();
            sc.AddSingleton<DeviceManagementViewModel>();

            // Factory for VideoTileViewModel (unique decoder+renderer per tile)
            sc.AddSingleton<Func<string, int, string, VideoTileViewModel>>(sp =>
                (deviceId, channelId, name) => new VideoTileViewModel(
                    deviceId, channelId, name,
                    sp.GetRequiredService<LiveEngine>(),
                    sp.GetRequiredService<IVideoDecoder>(),
                    sp.GetRequiredService<IVideoRenderer>()));

            sc.AddSingleton<LiveViewModel>();
            sc.AddSingleton<MainViewModel>();

            // ── Views
            sc.AddTransient<LiveView>();
            sc.AddTransient<PlaybackView>();
            sc.AddTransient<NotificationsView>();
            sc.AddTransient<DevicesView>(); // New view for devices
            sc.AddSingleton<MainWindow>();

            return sc.BuildServiceProvider();
        }

        // ── Startup ───────────────────────────────────────────────

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Services = BuildServices();

            // Global unhandled exception handlers
            DispatcherUnhandledException += (_, ex) =>
            {
                MessageBox.Show($"UI Error: {ex.Exception.Message}", "TvtVms Error");
                ex.Handled = true;
            };
            TaskScheduler.UnobservedTaskException += (_, ex) =>
                Current.Dispatcher.Invoke(() =>
                    MessageBox.Show($"Task Error: {ex.Exception.Message}", "TvtVms Error"));

            var window = Services.GetRequiredService<MainWindow>();
            window.DataContext = Services.GetRequiredService<MainViewModel>();
            window.Show();
        }

        // ── UI Thread helper ──────────────────────────────────────

        /// <summary>Marshal action to WPF dispatcher. Used from background task callbacks.</summary>
        public static Task UIThread(Action action)
        {
            if (Current.Dispatcher.CheckAccess()) { action(); return Task.CompletedTask; }
            return Current.Dispatcher.InvokeAsync(action, DispatcherPriority.Render).Task;
        }
    }

    // ─────────────────────────────────────────────────────────────────
    //  MainViewModel  —  navigation shell
    // ─────────────────────────────────────────────────────────────────

    public sealed partial class MainViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        private readonly LiveViewModel          _live;
        private readonly PlaybackViewModel      _playback;
        private readonly NotificationsViewModel _notifications;
        private readonly DeviceManagementViewModel _devices;

        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        private object _currentView = null!;

        public NotificationsViewModel Notifications => _notifications;

        public MainViewModel(
            LiveViewModel live, PlaybackViewModel playback, 
            NotificationsViewModel notifications, DeviceManagementViewModel devices)
        {
            _live          = live;
            _playback      = playback;
            _notifications = notifications;
            _devices       = devices;

            // Navigate to Live on motion click → Playback
            _live.NavigateToPlaybackRequested += async evt =>
            {
                NavigateTo("Playback");
                await _playback.NavigateFromMotionAsync(evt);
            };

            NavigateTo("Live"); // default page
        }

        [CommunityToolkit.Mvvm.Input.RelayCommand]
        public void Navigate(string page) => NavigateTo(page);

        private void NavigateTo(string page)
        {
            CurrentView = page switch
            {
                "Live"     => _live,
                "Playback" => _playback,
                "Devices"  => _devices,
                _          => _live
            };
        }
    }
}
