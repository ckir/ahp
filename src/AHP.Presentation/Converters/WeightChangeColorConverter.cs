using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts a weight change value to a color brush.
/// Positive changes = green, Negative changes = red, Zero = gray.
/// </summary>
public class WeightChangeColorConverter : IValueConverter
{
    /// <summary>
    /// Gets the singleton instance of the converter.
    /// </summary>
    public static readonly WeightChangeColorConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double change)
        {
            if (change > 0) return Brushes.Green;
            if (change < 0) return Brushes.Red;
            return Brushes.Gray;
        }
        return Brushes.Gray;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("WeightChangeColorConverter is a one-way converter.");
    }
}
