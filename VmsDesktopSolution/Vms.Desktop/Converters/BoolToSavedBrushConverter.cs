using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Vms.Desktop.Converters
{
    /// <summary>
    /// Converts a bool (IsSaved) to a colored brush:
    ///   true  = teal/green  (device already saved)
    ///   false = dark grey   (available to add)
    /// </summary>
    public class BoolToSavedBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isSaved = value is bool b && b;
            return isSaved
                ? new SolidColorBrush(Color.FromRgb(0x0D, 0x9A, 0x79)) // teal-green
                : new SolidColorBrush(Color.FromRgb(0x33, 0x41, 0x55)); // slate grey
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
