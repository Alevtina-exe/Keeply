using System.Globalization;

namespace Keeply.UI.Converters;

public class PercentageToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        double percent = value is double p ? p : 1.0;

        byte r = (byte)(percent < 0.5 ? 255 : (1 - percent) * 510);
        byte g = (byte)(percent > 0.5 ? 255 : percent * 510);

        return Color.FromRgb(r, g, (byte)0);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}