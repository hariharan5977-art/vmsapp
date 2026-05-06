using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace Vms.Desktop.Converters
{
    /// <summary>
    /// Returns Visible only when ALL bound boolean values are True.
    /// Used to show the main content area only after both login AND initialization are complete,
    /// preventing native Win32 HwndHost surfaces from bleeding through startup overlays.
    /// </summary>
    public class MultiBoolToVisibilityConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            bool allTrue = values.OfType<bool>().All(b => b);
            return allTrue ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
