using System;
using System.Globalization;
using System.Windows.Data;

namespace PL.Converters;

/// <summary>
/// Converter for editing TimeSpan values as hours (double) in TextBox
/// Converts TimeSpan to hours for display and hours back to TimeSpan for binding
/// </summary>
public class TimeSpanToHoursConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TimeSpan timeSpan)
        {
            return timeSpan.TotalHours.ToString("F1");
        }
        return "0.0";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string str && double.TryParse(str, out double hours))
        {
            return TimeSpan.FromHours(hours);
        }
        return TimeSpan.Zero;
    }
}
