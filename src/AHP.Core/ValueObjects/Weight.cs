namespace AHP.Core.ValueObjects;

/// <summary>
/// Represents a priority weight in the AHP/ANP model.
/// Weights are non-negative and typically sum to 1 across a set of alternatives.
/// </summary>
public readonly record struct Weight
{
    /// <summary>
    /// Gets the weight value.
    /// </summary>
    public double Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Weight"/> struct.
    /// </summary>
    /// <param name="value">The weight value. Must be non-negative.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is negative.</exception>
    private Weight(double value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Weight must be non-negative.");
        }
        Value = value;
    }

    /// <summary>
    /// Creates a weight from a double value.
    /// </summary>
    /// <param name="value">The weight value. Must be non-negative.</param>
    /// <returns>A <see cref="Weight"/> with the specified value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is negative.</exception>
    public static Weight FromDouble(double value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="Weight"/> to a <see cref="double"/>.
    /// </summary>
    /// <param name="w">The weight to convert.</param>
    /// <returns>The numeric value.</returns>
    public static implicit operator double(Weight w) => w.Value;

    /// <summary>
    /// Returns a string representation of the weight.
    /// </summary>
    /// <returns>The weight value formatted as a percentage.</returns>
    public override string ToString() => Value.ToString("P4", System.Globalization.CultureInfo.InvariantCulture);
}
