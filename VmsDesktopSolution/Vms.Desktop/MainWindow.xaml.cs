using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Vms.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ViewModels.SuperVmsMainViewModel();
        this.PreviewKeyDown += MainWindow_PreviewKeyDown;
        this.StateChanged += MainWindow_StateChanged;
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (this.WindowState == WindowState.Maximized)
        {
            // Fix WPF WindowStyle=None maximizing behind/under the taskbar
            var handle = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            var screen = System.Windows.Forms.Screen.FromHandle(handle);
            if (screen != null)
            {
                var presentationSource = PresentationSource.FromVisual(this);
                double dpiY = presentationSource?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;
                double dpiX = presentationSource?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;

                this.MaxHeight = screen.WorkingArea.Height / dpiY;
                this.MaxWidth = screen.WorkingArea.Width / dpiX;
            }
        }
        else
        {
            this.MaxHeight = double.PositiveInfinity;
            this.MaxWidth = double.PositiveInfinity;
        }
    }

    private void MainWindow_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == System.Windows.Input.Key.F12)
        {
            if (DataContext is ViewModels.SuperVmsMainViewModel vm)
            {
                vm.LiveViewModel.ToggleMonitorFullscreen();
            }
        }
    }

    private void Profile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Control ctrl && ctrl.ContextMenu != null)
        {
            ctrl.ContextMenu.PlacementTarget = ctrl;
            ctrl.ContextMenu.IsOpen = true;
        }
    }

    private void Logout_MenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SuperVmsMainViewModel vm)
        {
            if (vm.LogoutCommand != null && vm.LogoutCommand.CanExecute(null))
                vm.LogoutCommand.Execute(null);
        }
    }

    private void EditUser_MenuItem_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.SuperVmsMainViewModel vm)
        {
            if (vm.NavigateCommand != null && vm.NavigateCommand.CanExecute("Users"))
                vm.NavigateCommand.Execute("Users");
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void MinimizeBtn_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    private void MaximizeBtn_Click(object sender, RoutedEventArgs e)
    {
        this.WindowState = (this.WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
    }

    private void CloseBtn_Click(object sender, RoutedEventArgs e)
    {
        this.Close();
    }
}
