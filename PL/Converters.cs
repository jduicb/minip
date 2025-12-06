using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace PL;

/// <summary>
/// Converter for displaying boolean values as Yes/No
/// </summary>
public class BoolToYesNoConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? "Yes" : "No";
        return "No";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string strValue)
        {
            return strValue.Equals("Yes", StringComparison.OrdinalIgnoreCase);
        }
        throw new NotSupportedException("ConvertBack is not supported for BoolToYesNoConverter");
    }
}

/// <summary>
/// Converter that shows statistics section only in Edit mode (when ID > 0)
/// </summary>
public class IdToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int intValue && intValue > 0)
            return Visibility.Visible;
        
        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConvertBack is not supported for IdToVisibilityConverter");
    }
}

/// <summary>
/// Converter that returns true if value is 0 (for enabling ID field in Add mode)
/// </summary>
public class IsZeroConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int intValue)
            return intValue == 0;
        
        return false;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConvertBack is not supported for IsZeroConverter");
    }
}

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
            return timeSpan.TotalHours.ToString("F1", CultureInfo.CurrentCulture);
        }
        return "0.0";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string str && double.TryParse(str, NumberStyles.Float, CultureInfo.CurrentCulture, out double hours))
        {
            if (hours >= 0 && hours <= 87600)
            {
                return TimeSpan.FromHours(hours);
            }
        }
        return TimeSpan.Zero;
    }
}
