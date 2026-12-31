using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NumDeck.Platform;

namespace NumDeck.Controls
{
    /// <summary>Maps a tile palette key (accent, blue, green...) to a theme-aware brush.</summary>
    public sealed class TileBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var soft = string.Equals(parameter as string, "soft", StringComparison.OrdinalIgnoreCase);
            return TileBrushes.Get(value as string, soft);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }

    public sealed class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return string.IsNullOrWhiteSpace(value as string) ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
