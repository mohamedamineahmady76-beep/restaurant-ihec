using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace RestaurantIHEC.Utils.Converters
{
    /// <summary>
    /// Convertit une chaîne vide en Collapsed, non-vide en Visible
    /// </summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return Visibility.Collapsed;

            string text = value as string;
            return string.IsNullOrWhiteSpace(text) ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
