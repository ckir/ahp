namespace AHP.Core.ValueObjects;

/// <summary>
/// Represents a comparison value on the Saaty 1-9 scale.
/// Values represent the relative importance of one element over another.
/// </summary>
/// <remarks>
/// The Saaty scale ranges from 1 (equal importance) to 9 (extreme importance).
/// Reciprocal values are used for the reverse comparison (e.g., if A is 3 times more important than B,
/// then B is 1/3 times as important as A).
/// </remarks>
public readonly record struct ComparisonValue
{
    /// <summary>
    /// Gets the numeric value of the comparison.
    /// </summary>
    public double Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ComparisonValue"/> struct.
    /// </summary>
    /// <param name="value">The comparison value. Must be positive.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is not positive.</exception>
    private ComparisonValue(double value)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Comparison value must be positive.");
        }
        Value = value;
    }

    /// <summary>
    /// Creates a comparison value from the Saaty 1-9 scale.
    /// </summary>
    /// <param name="scale">The Saaty scale value (1-9).</param>
    /// <returns>A <see cref="ComparisonValue"/> with the specified scale.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="scale"/> is not between 1 and 9.</exception>
    public static ComparisonValue FromSaatyScale(int scale)
    {
        if (scale < 1 || scale > 9)
        {
            throw new ArgumentOutOfRangeException(nameof(scale), "Saaty scale must be between 1 and 9.");
        }
        return new ComparisonValue(scale);
    }

    /// <summary>
    /// Creates a comparison value from a double.
    /// </summary>
    /// <param name="value">The comparison value. Must be positive.</param>
    /// <returns>A <see cref="ComparisonValue"/> with the specified value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is not positive.</exception>
    public static ComparisonValue FromDouble(double value) => new(value);

    /// <summary>
    /// Returns the reciprocal of this comparison value.
    /// </summary>
    /// <returns>A new <see cref="ComparisonValue"/> representing the reciprocal.</returns>
    public ComparisonValue Reciprocal() => new(1.0 / Value);

    /// <summary>
    /// Implicitly converts a <see cref="ComparisonValue"/> to a <see cref="double"/>.
    /// </summary>
    /// <param name="v">The comparison value to convert.</param>
    /// <returns>The numeric value.</returns>
    public static implicit operator double(ComparisonValue v) => v.Value;

    /// <summary>
    /// Returns a string representation of the comparison value.
    /// </summary>
    /// <returns>The numeric value as a string.</returns>
    public override string ToString() => Value.ToString("G", System.Globalization.CultureInfo.InvariantCulture);
}
