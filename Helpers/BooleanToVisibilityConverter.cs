using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace RentalSystem.WPF.Helpers
{
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                bool invert = false;
                if (parameter != null && bool.TryParse(parameter.ToString(), out bool paramBool))
                {
                    invert = paramBool;
                }

                if (invert)
                {
                    boolValue = !boolValue;
                }

                return boolValue ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                bool invert = false;
                if (parameter != null && bool.TryParse(parameter.ToString(), out bool paramBool))
                {
                    invert = paramBool;
                }

                bool result = visibility == Visibility.Visible;
                return invert ? !result : result;
            }
            return false;
        }
    }
}