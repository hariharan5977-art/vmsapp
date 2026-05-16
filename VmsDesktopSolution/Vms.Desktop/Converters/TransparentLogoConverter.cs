using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Vms.Desktop.Converters
{
    public class TransparentLogoConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string path)
            {
                try
                {
                    var bitmap = new BitmapImage(new Uri(path, UriKind.Absolute));
                    var writeableBitmap = new WriteableBitmap(bitmap.PixelWidth, bitmap.PixelHeight, bitmap.DpiX, bitmap.DpiY, PixelFormats.Bgra32, null);
                    
                    int width = bitmap.PixelWidth;
                    int height = bitmap.PixelHeight;
                    int stride = width * 4;
                    byte[] pixels = new byte[height * stride];
                    
                    var convertedBitmap = new FormatConvertedBitmap(bitmap, PixelFormats.Bgra32, null, 0);
                    convertedBitmap.CopyPixels(pixels, stride, 0);
                    
                    for (int i = 0; i < pixels.Length; i += 4)
                    {
                        byte b = pixels[i];
                        byte g = pixels[i + 1];
                        byte r = pixels[i + 2];
                        
                        // 1. Aggressively remove white/off-white background and JPEG artifacts (halos)
                        // The logo is strictly Orange (high R, low G/B) and Green (high G, low R/B).
                        // Any pixel where ALL three channels are elevated is a white/gray artifact.
                        if (r > 90 && g > 90 && b > 90)
                        {
                            pixels[i + 3] = 0; // Set Alpha to 0 (Transparent)
                        }
                        
                        // 2. Erase the static toggle switch from the image!
                        // The toggle switch is located roughly in the bottom 55% of the image, 
                        // and takes up the left 80% of the width (leaving the 'N' on the right).
                        int x = (i / 4) % width;
                        int y = (i / 4) / width;
                        
                        if (y > height * 0.45 && x < width * 0.82)
                        {
                            pixels[i + 3] = 0; // Erase static toggle switch
                        }
                    }
                    
                    writeableBitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);
                    return writeableBitmap;
                }
                catch
                {
                    // Fallback if image fails to process
                }
            }
            return DependencyProperty.UnsetValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}
