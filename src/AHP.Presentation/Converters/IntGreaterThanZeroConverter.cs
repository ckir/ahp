using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts an integer to a boolean indicating whether it is greater than zero.
/// </summary>
public class IntGreaterThanZeroConverter : IValueConverter
{
    /// <summary>
    /// Gets the singleton instance of the converter.
    /// </summary>
    public static readonly IntGreaterThanZeroConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int intValue)
        {
            return intValue > 0;
        }
        if (value is long longValue)
        {
            return longValue > 0;
        }
        if (value is double doubleValue)
        {
            return doubleValue > 0;
        }
        return false;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("IntGreaterThanZeroConverter is a one-way converter.");
    }
}
