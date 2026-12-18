using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace AHP.Presentation.Converters;

/// <summary>
/// Converts the current step and step index (via ConverterParameter as integer) to a brush for the step indicator.
/// </summary>
public class StepToBrushConverter : IValueConverter
{
    /// <summary>
    /// Gets the brush for the active step.
    /// </summary>
    public static readonly IBrush ActiveBrush = new SolidColorBrush(Color.Parse("#1976D2"));

    /// <summary>
    /// Gets the brush for completed steps.
    /// </summary>
    public static readonly IBrush CompletedBrush = new SolidColorBrush(Color.Parse("#4CAF50"));

    /// <summary>
    /// Gets the brush for future steps.
    /// </summary>
    public static readonly IBrush FutureBrush = new SolidColorBrush(Color.Parse("#9E9E9E"));

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int currentStep && parameter is string paramStr && int.TryParse(paramStr, out int stepIndex))
        {
            if (stepIndex == currentStep)
            {
                return ActiveBrush;
            }
            else if (stepIndex < currentStep)
            {
                return CompletedBrush;
            }
        }
        return FutureBrush;
    }

    /// <inheritdoc />
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException("StepToBrushConverter is a one-way converter.");
    }
}
