using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace Vms.Desktop.Views.Dialogs
{
    public partial class ManualChannelDialog : Window
    {
        public ObservableCollection<int> WhitelistedIndices { get; private set; }
        public bool WasUpdated { get; private set; }

        public ManualChannelDialog(List<int> currentIndices)
        {
            InitializeComponent();
            WhitelistedIndices = new ObservableCollection<int>(currentIndices ?? new List<int>());
            WhitelistListBox.ItemsSource = WhitelistedIndices;
            IndexBox.Focus();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(IndexBox.Text, out int index))
            {
                if (index < 0 || index > 255)
                {
                    MessageBox.Show("Please enter a valid channel index (0-255).");
                    return;
                }

                if (!WhitelistedIndices.Contains(index))
                {
                    WhitelistedIndices.Add(index);
                    WasUpdated = true;
                }
                else
                {
                    MessageBox.Show($"Channel {index} is already whitelisted.");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric index.");
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is int index)
            {
                WhitelistedIndices.Remove(index);
                WasUpdated = true;
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
