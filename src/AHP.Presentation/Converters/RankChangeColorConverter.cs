using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts a rank change value to a color brush.
/// Positive (improved rank) = green, Negative (worsened rank) = red, Zero = gray.
/// </summary>
public class RankChangeColorConverter : IValueConverter
{
    /// <summary>
    /// Gets the singleton instance of the converter.
    /// </summary>
    public static readonly RankChangeColorConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int change)
        {
            if (change > 0) return Brushes.Green; // Improved rank (lower number)
            if (change < 0) return Brushes.Red;   // Worsened rank (higher number)
            return Brushes.Gray;
        }
        return Brushes.Gray;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("RankChangeColorConverter is a one-way converter.");
    }
}
