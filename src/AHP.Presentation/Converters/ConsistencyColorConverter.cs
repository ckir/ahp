using Avalonia.Data.Converters;
using Avalonia.Media;
using AHP.Core.Models;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts ConsistencyRatio to a color brush for visual indication.
/// Green = Acceptable (CR &lt;= 0.1), Yellow/Orange = Warning (0.1 &lt; CR &lt;= 0.2), Red = High Inconsistency (CR > 0.2).
/// </summary>
public class ConsistencyColorConverter : IValueConverter
{
    /// <summary>
    /// Gets the brush for acceptable consistency (green).
    /// </summary>
    public static readonly IBrush AcceptableBrush = new SolidColorBrush(Color.Parse("#4CAF50"));

    /// <summary>
    /// Gets the brush for warning consistency (orange).
    /// </summary>
    public static readonly IBrush WarningBrush = new SolidColorBrush(Color.Parse("#FF9800"));

    /// <summary>
    /// Gets the brush for high inconsistency (red).
    /// </summary>
    public static readonly IBrush HighInconsistencyBrush = new SolidColorBrush(Color.Parse("#F44336"));

    /// <summary>
    /// Gets the brush for unknown/neutral consistency (gray).
    /// </summary>
    public static readonly IBrush NeutralBrush = new SolidColorBrush(Color.Parse("#9E9E9E"));

    /// <summary>
    /// Converts a ConsistencyRatio to a color brush.
    /// </summary>
    /// <param name="value">The ConsistencyRatio to convert.</param>
    /// <param name="targetType">The target type (typically IBrush).</param>
    /// <param name="parameter">Optional parameter.</param>
    /// <param name="culture">The culture to use.</param>
    /// <returns>A brush representing the consistency level.</returns>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is ConsistencyRatio cr)
        {
            if (cr.Value <= 0.1)
            {
                return AcceptableBrush;
            }
            else if (cr.Value <= 0.2)
            {
                return WarningBrush;
            }
            else
            {
                return HighInconsistencyBrush;
            }
        }

        if (value is double d)
        {
            if (d <= 0.1)
            {
                return AcceptableBrush;
            }
            else if (d <= 0.2)
            {
                return WarningBrush;
            }
            else
            {
                return HighInconsistencyBrush;
            }
        }

        return NeutralBrush;
    }

    /// <summary>
    /// Not implemented - one-way converter only.
    /// </summary>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ConsistencyColorConverter is a one-way converter.");
    }
}
