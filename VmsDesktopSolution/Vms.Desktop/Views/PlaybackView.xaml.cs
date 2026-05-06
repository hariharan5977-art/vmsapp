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
        public PlaybackView()
        {
            InitializeComponent();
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
            if (DeviceTreeView.SelectedItem is ViewModels.ChannelNodeViewModel channel && DataContext is ViewModels.PlaybackViewModel vm)
            {
                vm.PlayChannel(channel);
                if (vm.PlayCommand.CanExecute(null)) vm.PlayCommand.Execute(null);
            }
        }
    }
}
