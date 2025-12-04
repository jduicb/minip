using System.Globalization;
using System.Windows.Data;

namespace PL.Converters;

/// <summary>
/// Converter for displaying boolean values as Yes/No in Hebrew
/// </summary>
public class BoolToYesNoConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
            return boolValue ? "??" : "??";
        return "??";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
