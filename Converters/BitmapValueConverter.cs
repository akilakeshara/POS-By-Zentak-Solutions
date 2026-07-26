using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using System;
using System.Globalization;
using System.IO;

namespace PosApp.Converters;

public class BitmapValueConverter : IValueConverter
{
    public static readonly BitmapValueConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string rawUri && targetType.IsAssignableFrom(typeof(Bitmap)))
        {
            if (File.Exists(rawUri))
            {
                try
                {
                    return new Bitmap(rawUri);
                }
                catch
                {
                    // If image is corrupt or fails to load, return null.
                    return null;
                }
            }
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
