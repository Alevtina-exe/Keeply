using Keeply.Core.Enums;
using Keeply.Core.Extensions;
using System.Globalization;

namespace Keeply.UI.Converters
{
    public class MeasureToDescriptionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Measure measure)
            {
                return measure.GetDescription();
            }

            return "?";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
