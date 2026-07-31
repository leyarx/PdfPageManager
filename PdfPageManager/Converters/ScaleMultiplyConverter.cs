using System;
using System.Globalization;
using System.Windows.Data;

namespace PdfPageManager.Converters
{
    public class ScaleMultiplyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var scale = System.Convert.ToDouble(value, culture);
            var baseSize = parameter != null ? System.Convert.ToDouble(parameter, culture) : 150.0;
            return scale * baseSize;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotSupportedException();
    }
}
