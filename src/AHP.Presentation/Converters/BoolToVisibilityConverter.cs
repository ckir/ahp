using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts a boolean to a boolean (for IsVisible binding with optional inversion).
/// </summary>
public class BoolToVisibilityConverter : IValueConverter
{
    /// <summary>
    /// Gets the singleton instance of the converter.
    /// </summary>
    public static readonly BoolToVisibilityConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool boolValue)
        {
            var inverse = parameter as string == "inverse";
            return inverse ? !boolValue : boolValue;
        }
        return false;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("BoolToVisibilityConverter is a one-way converter.");
    }
}
