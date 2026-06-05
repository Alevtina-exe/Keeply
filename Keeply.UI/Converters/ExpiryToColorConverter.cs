using System.Globalization;
using Keeply.Core.Entities;

namespace Keeply.UI.Converters;

public class ExpiryToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is InventoryItem item && item.ExpiresAt.HasValue)
        {
            var daysLeft = (item.ExpiresAt.Value - DateTime.Now).TotalDays;

            if (daysLeft < -1) return Colors.Black;
            if (daysLeft <= 3) return Colors.Red;
            
        }

        return Colors.DarkGray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}