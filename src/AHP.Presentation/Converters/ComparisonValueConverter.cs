using Avalonia.Data.Converters;
using AHP.Core.ValueObjects;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts ComparisonValue to/from string for display in UI.
/// </summary>
public class ComparisonValueConverter : IValueConverter
{
    /// <summary>
    /// Converts a ComparisonValue to a display string.
    /// </summary>
    /// <param name="value">The ComparisonValue to convert.</param>
    /// <param name="targetType">The target type (typically string).</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">The culture to use for formatting.</param>
    /// <returns>A string representation of the comparison value.</returns>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ComparisonValue cv)
        {
            // For diagonal elements (value = 1), show "1.00"
            // For Saaty scale values, show as integer
            // For reciprocal values, show as fraction or decimal
            if (Math.Abs(cv.Value - 1.0) < 0.001)
            {
                return "1";
            }
            
            // Check if it's a standard Saaty scale value (1-9)
            if (cv.Value >= 1 && cv.Value <= 9 && Math.Abs(cv.Value - Math.Round(cv.Value)) < 0.001)
            {
                return cv.Value.ToString("F0", culture);
            }

            // Check if it's a reciprocal of a Saaty scale value
            var reciprocal = 1.0 / cv.Value;
            if (reciprocal >= 1 && reciprocal <= 9 && Math.Abs(reciprocal - Math.Round(reciprocal)) < 0.001)
            {
                return $"1/{((int)Math.Round(reciprocal)).ToString(culture)}";
            }

            // Default: show as decimal with 3 decimal places
            return cv.Value.ToString("F3", culture);
        }

        return string.Empty;
    }

    /// <summary>
    /// Converts a string back to a ComparisonValue.
    /// </summary>
    /// <param name="value">The string value to convert.</param>
    /// <param name="targetType">The target type (ComparisonValue).</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">The culture to use for parsing.</param>
    /// <returns>A ComparisonValue instance.</returns>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string str && !string.IsNullOrWhiteSpace(str))
        {
            str = str.Trim();

            // Handle fraction format (e.g., "1/3")
            if (str.Contains('/'))
            {
                var parts = str.Split('/');
                if (parts.Length == 2 && 
                    double.TryParse(parts[0], NumberStyles.Any, culture, out var num) &&
                    double.TryParse(parts[1], NumberStyles.Any, culture, out var denom) &&
                    denom != 0)
                {
                    return ComparisonValue.FromDouble(num / denom);
                }
            }

            // Handle decimal or integer
            if (double.TryParse(str, NumberStyles.Any, culture, out var parsedValue))
            {
                return ComparisonValue.FromDouble(parsedValue);
            }
        }

        return ComparisonValue.FromSaatyScale(1);
    }
}