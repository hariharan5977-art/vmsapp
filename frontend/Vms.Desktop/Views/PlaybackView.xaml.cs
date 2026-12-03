using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Vms.Desktop.Views
{
    using Vms.Desktop.ViewModels;

    public partial class PlaybackView : System.Windows.Controls.UserControl
    {
        private Window? _parentWindow;

        public PlaybackView()
        {
            InitializeComponent();
            this.Loaded += PlaybackView_Loaded;
            this.Unloaded += PlaybackView_Unloaded;
        }

        private void PlaybackView_Loaded(object sender, RoutedEventArgs e)
        {
            _parentWindow = Window.GetWindow(this);
            if (_parentWindow != null)
            {
                _parentWindow.StateChanged += ParentWindow_StateChanged;
            }
        }

        private void PlaybackView_Unloaded(object sender, RoutedEventArgs e)
        {
            if (_parentWindow != null)
            {
                _parentWindow.StateChanged -= ParentWindow_StateChanged;
                _parentWindow = null;
            }
        }

        private void ParentWindow_StateChanged(object? sender, EventArgs e)
        {
            if (_parentWindow == null) return;
            if (_parentWindow.WindowState != WindowState.Minimized)
            {
                if (DataContext is PlaybackViewModel vm && !vm.IsPlaying)
                {
                    _ = vm.RestorePausedFrameAsync();
                }
            }
        }

        private void LogToFile(string message)
        {
            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "vms_debug.log");
                System.IO.File.AppendAllText(path, $"[{DateTime.Now:HH:mm:ss.fff}] [UI_View] {message}\n");
            }
            catch { }
        }

        private void DeviceTreeView_SelectedItemChanged(object sender, System.Windows.RoutedPropertyChangedEventArgs<object> e)
        {
            LogToFile($"Selection Changed: {e.NewValue?.GetType().Name ?? "NULL"}");
            if (e.NewValue is ChannelNodeViewModel channel && DataContext is PlaybackViewModel vm)
            {
                vm.PlayChannel(channel);
            }
        }

        private void DeviceTreeView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Handled by SelectedItemChanged to prevent race conditions and stream collisions
        }
    }
}
