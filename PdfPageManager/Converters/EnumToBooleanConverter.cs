using System;
using System.Globalization;
using System.Windows.Data;

namespace PdfPageManager.Converters
{
    public class EnumToBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value?.ToString() == parameter?.ToString();

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool isChecked && isChecked && parameter != null
                ? Enum.Parse(targetType, parameter.ToString()!)
                : Binding.DoNothing;
    }
}
