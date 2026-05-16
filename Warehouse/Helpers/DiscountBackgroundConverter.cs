using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Warehouse.Controls.Helpers
{
    public class DiscountBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal discount && discount > 0)
                return new SolidColorBrush(Colors.LightGreen);
            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}