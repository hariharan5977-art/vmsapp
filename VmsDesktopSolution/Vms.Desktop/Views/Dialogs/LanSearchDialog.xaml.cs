using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Vms.Desktop.Models;
using Vms.Desktop.Services;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class LanSearchDialog : Window
    {
        private readonly ApiService _apiService;
        private readonly string? _currentUserId;
        private List<LanDeviceInfo> _allDevices = new();

        public LanDeviceInfo? SelectedDevice { get; private set; }

        public LanSearchDialog(string? currentUserId = null)
        {
            InitializeComponent();
            _apiService = new ApiService();
            _currentUserId = currentUserId;
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            SearchBtn.IsEnabled = false;
            SelectBtn.IsEnabled = false;
            StatusText.Text = "⏳  Scanning network for cameras and NVRs... (5-10 seconds)";
            DeviceList.ItemsSource = null;
            CountLabel.Text = string.Empty;

            try
            {
                _allDevices = await _apiService.LanSearchAsync(10, _currentUserId);
                ApplyFilter();

                int saved = _allDevices.Count(d => d.IsSaved);
                StatusText.Text = $"✓  Scan complete — {_allDevices.Count} device(s) found, {saved} already saved.";
                CountLabel.Text = $"{_allDevices.Count} device(s)";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"❌  Error: {ex.Message}";
            }
            finally
            {
                SearchBtn.IsEnabled = true;
            }
        }

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (DeviceList == null || _allDevices == null || _allDevices.Count == 0)
            {
                if (DeviceList != null) DeviceList.ItemsSource = null;
                return;
            }

            IEnumerable<LanDeviceInfo> filtered = _allDevices;
            
            // Check for null because this can be called during InitializeComponent
            if (FilterNvr != null && FilterNvr.IsChecked == true)
                filtered = _allDevices.Where(d => d.Port == 6036 || d.Port == 37777 || d.DeviceType?.Contains("NVR", StringComparison.OrdinalIgnoreCase) == true);
            else if (FilterIpc != null && FilterIpc.IsChecked == true)
                filtered = _allDevices.Where(d => d.Port == 9008 || d.DeviceType?.Contains("IPC", StringComparison.OrdinalIgnoreCase) == true);

            DeviceList.ItemsSource = filtered.OrderBy(d => d.IsSaved ? 0 : 1).ThenBy(d => d.IpAddress).ToList();
        }

        private void DeviceList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectBtn.IsEnabled = DeviceList.SelectedItem != null;
        }

        private void Select_Click(object sender, RoutedEventArgs e)
        {
            if (DeviceList.SelectedItem is LanDeviceInfo device)
            {
                SelectedDevice = device;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Please select a device from the list first.", "No Device Selected",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
