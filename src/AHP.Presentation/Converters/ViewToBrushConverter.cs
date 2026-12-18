using Avalonia.Data.Converters;
using Avalonia.Media;
using AHP.Presentation.ViewModels;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts the current view type to a brush for navigation button highlighting.
/// </summary>
public class ViewToBrushConverter : IValueConverter
{
    /// <summary>
    /// Gets the brush for the active view.
    /// </summary>
    public static readonly IBrush ActiveBrush = new SolidColorBrush(Color.Parse("#E3F2FD"));

    /// <summary>
    /// Gets the brush for inactive views.
    /// </summary>
    public static readonly IBrush InactiveBrush = Brushes.Transparent;

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is MainViewType currentView && parameter is string paramStr && Enum.TryParse<MainViewType>(paramStr, out var targetView))
        {
            return currentView == targetView ? ActiveBrush : InactiveBrush;
        }
        return InactiveBrush;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("ViewToBrushConverter is a one-way converter.");
    }
}
