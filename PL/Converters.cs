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
/// Converter that returns true when in Update mode (ID > 0), false in Add mode
/// Used for setting IsReadOnly on fields that cannot be edited after creation
/// Stage 5 requirement - Section 9.8
/// Supports 'inverse' parameter to invert the result
/// </summary>
public class ConvertUpdateToTrue : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Returns true if ID > 0 (Update mode), false if ID = 0 (Add mode)
        bool result = value is int id && id > 0;
        
        // Support "inverse" parameter to flip the result
        if (parameter is string param && param.Equals("inverse", StringComparison.OrdinalIgnoreCase))
            result = !result;
        
        return result;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConvertBack is not supported for ConvertUpdateToTrue");
    }
}

/// <summary>
/// Converter that returns Visible when in Update mode (ID > 0), Collapsed in Add mode
/// Used for showing elements only in Update mode (e.g., statistics, delete button)
/// Stage 5 requirement - Section 9.8
/// </summary>
public class ConvertUpdateToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Show only in Update mode (ID > 0)
        return (value is int id && id > 0) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConvertBack is not supported for ConvertUpdateToVisible");
    }
}

/// <summary>
/// Converter that returns Visible when in Add mode (ID = 0), Collapsed in Update mode
/// Used for showing elements only in Add mode
/// Stage 5 requirement - Section 9.8
/// </summary>
public class ConvertAddToVisible : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // Show only in Add mode (ID = 0)
        return (value is int id && id == 0) ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConvertBack is not supported for ConvertAddToVisible");
    }
}

/// <summary>
/// Converter for editing TimeSpan values as hours (double) in TextBox
/// Converts TimeSpan to hours for display and hours back to TimeSpan for binding
/// </summary>
public class TimeSpanToHoursConverter : IValueConverter
{
    // Maximum 10 years (reasonable limit for system configuration)
    private const double MAX_HOURS = 87600; // 10 years
    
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
            if (hours < 0)
                throw new ArgumentException("Hours cannot be negative");
                
            if (hours > MAX_HOURS)
                throw new ArgumentException($"Hours cannot exceed {MAX_HOURS} (approximately 10 years)");
                
            return TimeSpan.FromHours(hours);
        }
        
        // Return original value on parse error (prevents losing user input)
        throw new FormatException("Invalid hours format. Please enter a valid number.");
    }
}
