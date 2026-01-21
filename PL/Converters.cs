using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace PL;

/// <summary>
/// Converts a boolean value to "Yes" or "No".
/// </summary>
public class BoolToYesNoConverter : IValueConverter
{
    /// <summary>
    /// Converts a boolean value to a display string.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// "Yes" or "No".
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? "Yes" : "No";
        return "No";
    }

    /// <summary>
    /// Converts a display string back to a boolean.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// True if the value represents "Yes"; otherwise, false.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown if value is not a string.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string strValue)
        {
            return strValue.Equals("Yes", StringComparison.OrdinalIgnoreCase);
        }
        throw new NotSupportedException();
    }
}

/// <summary>
/// Inverts a boolean value.
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    /// <summary>
    /// Inverts a boolean value.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Inverted boolean value.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;
        return true;
    }

    /// <summary>
    /// Inverts a boolean value back.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Inverted boolean value.
    /// </returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return !boolValue;
        return true;
    }
}

/// <summary>
/// Converts an id value to a visibility value.
/// </summary>
public class IdToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Converts an integer id to a visibility value.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Visible if id is greater than zero; otherwise, collapsed.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int intValue && intValue > 0)
            return Visibility.Visible;

        return Visibility.Collapsed;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts an integer value to a boolean indicating whether it is zero.
/// </summary>
public class IsZeroConverter : IValueConverter
{
    /// <summary>
    /// Converts an integer to a boolean.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// True if the value is zero; otherwise, false.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int intValue)
            return intValue == 0;

        return false;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts an id value to a boolean used for update scenarios.
/// </summary>
public class ConvertUpdateToTrue : IValueConverter
{
    /// <summary>
    /// Converts an id to a boolean, with optional inversion.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// True if id is greater than zero (or its inverse when requested).
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool result = value is int id && id > 0;

        if (parameter is string param && param.Equals("inverse", StringComparison.OrdinalIgnoreCase))
            result = !result;

        return result;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts an id value to a visibility for update scenarios.
/// </summary>
public class ConvertUpdateToVisible : IValueConverter
{
    /// <summary>
    /// Converts an id to a visibility value.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Visible if id is greater than zero; otherwise, collapsed.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (value is int id && id > 0) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts an id value to a visibility for add scenarios.
/// </summary>
public class ConvertAddToVisible : IValueConverter
{
    /// <summary>
    /// Converts an id to a visibility value.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Visible if id is zero; otherwise, collapsed.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (value is int id && id == 0) ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts between TimeSpan and its total hours representation.
/// </summary>
public class TimeSpanToHoursConverter : IValueConverter
{
    /// <summary>
    /// Converts a TimeSpan to a double number of hours.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Total hours as a double.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TimeSpan timeSpan)
            return timeSpan.TotalHours;
        return 0.0;
    }

    /// <summary>
    /// Converts a double number of hours to a TimeSpan.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// TimeSpan value.
    /// </returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double hours)
            return TimeSpan.FromHours(hours);

        if (double.TryParse(value?.ToString(), out double h))
            return TimeSpan.FromHours(h);

        return TimeSpan.Zero;
    }
}

/// <summary>
/// Converts a CourierInList to a boolean indicating whether the courier can be deleted.
/// A courier can only be deleted if they have no delivery history (no completed deliveries)
/// and no current active order.
/// </summary>
public class CanDeleteCourierConverter : IValueConverter
{
    /// <summary>
    /// Converts a CourierInList to a boolean.
    /// </summary>
    /// <param name="value">Source value (CourierInList).</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// True if courier can be deleted (no history and no active order); otherwise, false.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is BO.CourierInList courier)
        {
            bool hasNoHistory = courier.OnTimeDeliveries == 0 && courier.LateDeliveries == 0;
            bool hasNoActiveOrder = !courier.CurrentOrderId.HasValue;
            return hasNoHistory && hasNoActiveOrder;
        }
        return false;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts a DeliveryType enum value to a background color brush.
/// Used to visually distinguish different delivery types in the UI.
/// </summary>
public class DeliveryTypeToColorConverter : IValueConverter
{
    /// <summary>
    /// Converts a DeliveryType to a color brush.
    /// </summary>
    /// <param name="value">Source value (DeliveryType).</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// A color brush based on the delivery type.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is BO.DeliveryType type)
        {
            return type switch
            {
                BO.DeliveryType.Foot => Brushes.LightBlue,
                BO.DeliveryType.Bicycle => Brushes.LightCyan,
                BO.DeliveryType.Motorcycle => Brushes.LightYellow,
                BO.DeliveryType.Car => Brushes.LightGreen,
                _ => Brushes.Transparent
            };
        }
        return Brushes.Transparent;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">Source value.</param>
    /// <param name="targetType">Target type.</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">Culture info.</param>
    /// <returns>
    /// Always throws.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts Validation.Errors collection to the first error's ErrorContent.
/// Used to safely bind ToolTip to validation message without indexing in XAML.
/// </summary>
public class FirstValidationErrorConverter : IValueConverter
{
    /// <summary>
    /// Converts the errors collection to a single error message string.
    /// </summary>
    /// <param name="value">The validation errors collection.</param>
    /// <param name="targetType">The target binding type.</param>
    /// <param name="parameter">Optional converter parameter.</param>
    /// <param name="culture">The culture info.</param>
    /// <returns>
    /// The error content of the first error if it exists; otherwise null.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        if (value is System.Collections.IList list && list.Count > 0)
        {
            if (list[0] is ValidationError err)
                return err.ErrorContent;

            // Some frameworks expose errors as objects with ErrorContent property
            var first = list[0];
            var prop = first.GetType().GetProperty("ErrorContent");
            if (prop != null)
                return prop.GetValue(first);
        }

        return null;
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <param name="value">The source value.</param>
    /// <param name="targetType">The target type.</param>
    /// <param name="parameter">The converter parameter.</param>
    /// <param name="culture">The culture info.</param>
    /// <returns>
    /// Always throws NotSupportedException.
    /// </returns>
    /// <exception cref="NotSupportedException">Thrown always.</exception>
    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

/// <summary>
/// Converts between int and string for TextBox bindings where empty input should map to 0.
/// Safely handles empty strings and invalid input by returning Binding.DoNothing on parse failure.
/// </summary>
public class IntToStringConverter : IValueConverter
{
    /// <summary>
    /// Converts an integer value to a string representation.
    /// </summary>
    /// <param name="value">The integer value to convert.</param>
    /// <param name="targetType">The target binding type.</param>
    /// <param name="parameter">Optional converter parameter.</param>
    /// <param name="culture">The culture info.</param>
    /// <returns>
    /// Empty string if value is null or 0; otherwise the string representation of the integer.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return string.Empty;
        if (value is int i)
            return i == 0 ? string.Empty : i.ToString();
        return value.ToString() ?? string.Empty;
    }

    /// <summary>
    /// Converts a string back to an integer.
    /// </summary>
    /// <param name="value">The string value to convert.</param>
    /// <param name="targetType">The target binding type.</param>
    /// <param name="parameter">Optional converter parameter.</param>
    /// <param name="culture">The culture info.</param>
    /// <returns>
    /// 0 if the string is empty or whitespace; the parsed integer if valid; otherwise Binding.DoNothing.
    /// </returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = value as string;
        if (string.IsNullOrWhiteSpace(s))
            return 0; // empty -> default id 0

        if (int.TryParse(s, out int i))
            return i;

        // Invalid format - do not update source, keep previous value
        return Binding.DoNothing;
    }
}

/// <summary>
/// Converts between nullable double and string for TextBox bindings where empty input should map to null.
/// Safely handles empty strings and invalid input by returning Binding.DoNothing on parse failure.
/// </summary>
public class NullableDoubleToStringConverter : IValueConverter
{
    /// <summary>
    /// Converts a nullable double value to a string representation.
    /// </summary>
    /// <param name="value">The nullable double value to convert.</param>
    /// <param name="targetType">The target binding type.</param>
    /// <param name="parameter">Optional converter parameter.</param>
    /// <param name="culture">The culture info.</param>
    /// <returns>
    /// Empty string if value is null; otherwise the string representation formatted with InvariantCulture.
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
            return string.Empty;
        if (value is double d)
            return d.ToString(CultureInfo.InvariantCulture);
        if (value is double?)
            return (value as double?)?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        return value.ToString() ?? string.Empty;
    }

    /// <summary>
    /// Converts a string back to a nullable double.
    /// </summary>
    /// <param name="value">The string value to convert.</param>
    /// <param name="targetType">The target binding type.</param>
    /// <param name="parameter">Optional converter parameter.</param>
    /// <param name="culture">The culture info.</param>
    /// <returns>
    /// Null if the string is empty or whitespace; the parsed double if valid; otherwise Binding.DoNothing.
    /// </returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = value as string;
        if (string.IsNullOrWhiteSpace(s))
            return null; // empty -> null for nullable double

        if (double.TryParse(s, System.Globalization.NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
            return d;

        // Invalid format - do not update source, keep previous value
        return Binding.DoNothing;
    }
}
