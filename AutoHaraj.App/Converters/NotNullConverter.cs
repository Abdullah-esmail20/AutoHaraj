// Converters — Bir değerin null olup olmadığını boolean'a çevirir
using System.Globalization;

namespace AutoHaraj.App.Converters;

// IsVisible binding'leri için kullanılır
// ConverterParameter="invert" ile sonucu ters çevirebilirsin
public class NotNullConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        bool hasValue;

        if (value is null) hasValue = false;
        else if (value is string s) hasValue = !string.IsNullOrWhiteSpace(s);
        else hasValue = true;

        // Eğer parameter "invert" ise sonucu ters çevir
        if (parameter?.ToString()?.ToLowerInvariant() == "invert")
            return !hasValue;

        return hasValue;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}