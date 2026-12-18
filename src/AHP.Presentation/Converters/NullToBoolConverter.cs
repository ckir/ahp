using Avalonia.Data.Converters;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts a nullable value to a boolean indicating whether it has a value.
/// </summary>
public class NullToBoolConverter : IValueConverter
{
    /// <summary>
    /// Gets the singleton instance of the converter.
    /// </summary>
    public static readonly NullToBoolConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value != null;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("NullToBoolConverter is a one-way converter.");
    }
}
