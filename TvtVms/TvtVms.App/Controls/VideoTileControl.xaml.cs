using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TvtVms.App.ViewModels;

namespace TvtVms.App.Controls
{
    public partial class VideoTileControl : UserControl
    {
        // ── Dependency properties (passed in from LiveView) ───────

        public static readonly DependencyProperty StartTalkCommandProperty =
            DependencyProperty.Register(nameof(StartTalkCommand), typeof(ICommand), typeof(VideoTileControl));
        public static readonly DependencyProperty StopTalkCommandProperty =
            DependencyProperty.Register(nameof(StopTalkCommand), typeof(ICommand), typeof(VideoTileControl));
        public static readonly DependencyProperty SelectCommandProperty =
            DependencyProperty.Register(nameof(SelectCommand), typeof(ICommand), typeof(VideoTileControl));

        public ICommand? StartTalkCommand  { get => (ICommand?)GetValue(StartTalkCommandProperty); set => SetValue(StartTalkCommandProperty, value); }
        public ICommand? StopTalkCommand   { get => (ICommand?)GetValue(StopTalkCommandProperty);  set => SetValue(StopTalkCommandProperty, value); }
        public ICommand? SelectCommand     { get => (ICommand?)GetValue(SelectCommandProperty);    set => SetValue(SelectCommandProperty, value); }

        public VideoTileControl() => InitializeComponent();

        // ── HWND created by D3D11Host ─────────────────────────────

        private void RenderHost_HwndCreated(object sender, System.IntPtr hwnd)
        {
            if (DataContext is VideoTileViewModel vm)
                vm.AttachRenderHandle(hwnd);
        }

        // ── Press-and-hold mic ────────────────────────────────────

        private void MicBtn_Down(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            StartTalkCommand?.Execute(DataContext);
        }

        private void MicBtn_Up(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            StopTalkCommand?.Execute(null);
        }

        // ── Fullscreen (per-tile) ─────────────────────────────────

        private bool _isFullscreen;
        private Window? _fsWindow;

        private void FullscreenBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isFullscreen)
            {
                _fsWindow = new Window
                {
                    WindowStyle          = WindowStyle.None,
                    WindowState          = WindowState.Maximized,
                    Background           = System.Windows.Media.Brushes.Black,
                    ResizeMode           = ResizeMode.NoResize,
                    ShowInTaskbar        = false,
                    Content              = new VideoTileControl { DataContext = DataContext }
                };
                _fsWindow.KeyDown += (_, ke) => { if (ke.Key == Key.Escape || ke.Key == Key.F) ExitFullscreen(); };
                _fsWindow.Show();
                _isFullscreen = true;
            }
            else ExitFullscreen();
        }

        private void ExitFullscreen()
        {
            _fsWindow?.Close();
            _fsWindow = null;
            _isFullscreen = false;
        }
    }
}
