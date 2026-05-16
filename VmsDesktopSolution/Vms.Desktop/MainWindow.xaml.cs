using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace Vms.Desktop;

public partial class MainWindow : Window
{
    // ── DWM Rounded Corners (Windows 11) ───────────────────────────────────────
    // Rounds the OS-level window frame via the graphics compositor.
    // This has zero effect on WPF layout, WindowsFormsHost, or any video pipeline.
    private enum DwmWindowCornerPreference
    {
        DWMWCP_DEFAULT    = 0,
        DWMWCP_DONOTROUND = 1,
        DWMWCP_ROUND      = 2,
        DWMWCP_ROUNDSMALL = 3
    }

    [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern long DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

    private void ApplyRoundedCorners(bool rounded)
    {
        try
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;
            int pref = (int)(rounded ? DwmWindowCornerPreference.DWMWCP_ROUND
                                     : DwmWindowCornerPreference.DWMWCP_DONOTROUND);
            DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
        }
        catch { /* DWM not available on Windows 10 or earlier — silently skip */ }
    }
    // ──────────────────────────────────────────────────────────────────────────

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new ViewModels.SuperVmsMainViewModel();
        this.SourceInitialized += (s, e) => ApplyRoundedCorners(true);
        this.PreviewKeyDown += MainWindow_PreviewKeyDown;
        this.StateChanged += MainWindow_StateChanged;
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (this.WindowState == WindowState.Maximized)
        {
            // Maximized windows should have square corners (OS convention)
            ApplyRoundedCorners(false);

            // Fix WPF WindowStyle=None maximizing behind/under the taskbar
            var handle = new WindowInteropHelper(this).Handle;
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
            // Restore rounded corners when window returns to normal state
            ApplyRoundedCorners(true);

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
