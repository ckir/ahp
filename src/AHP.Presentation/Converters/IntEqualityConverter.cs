using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts an integer to a boolean indicating whether it equals the parameter value.
/// </summary>
public class IntEqualityConverter : IValueConverter
{
    /// <summary>
    /// Gets the singleton instance of the converter.
    /// </summary>
    public static readonly IntEqualityConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue && parameter is string paramStr && int.TryParse(paramStr, out int paramValue))
        {
            return intValue == paramValue;
        }
        return false;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("IntEqualityConverter is a one-way converter.");
    }
}
