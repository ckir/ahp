namespace AHP.Core.Models;

/// <summary>
/// Represents the consistency ratio (CR) of a pairwise comparison matrix.
/// CR = CI / RI where CI is the Consistency Index and RI is the Random Index.
/// A CR ≤ 0.1 is generally considered acceptable.
/// </summary>
/// <param name="Value">The consistency ratio value.</param>
public readonly record struct ConsistencyRatio(double Value)
{
    /// <summary>
    /// Saaty's Random Index values for matrix sizes 1-10.
    /// Index corresponds to matrix size (RI[1] = 0, RI[2] = 0, RI[3] = 0.58, etc.).
    /// For sizes > 10, RI[10] is used as an approximation.
    /// </summary>
    public static readonly double[] RandomIndex =
    {
        0.00,   // n=0 (unused)
        0.00,   // n=1
        0.00,   // n=2
        0.58,   // n=3
        0.90,   // n=4
        1.12,   // n=5
        1.24,   // n=6
        1.32,   // n=7
        1.41,   // n=8
        1.45,   // n=9
        1.49    // n=10
    };

    /// <summary>
    /// Gets a value indicating whether the consistency ratio is acceptable (≤ 0.1).
    /// </summary>
    public bool IsAcceptable => Value <= 0.1;

    /// <summary>
    /// Gets a value indicating whether the consistency ratio indicates high inconsistency (> 0.2).
    /// </summary>
    public bool IsHigh => Value > 0.2;

    /// <summary>
    /// Gets the Random Index for the specified matrix size.
    /// </summary>
    /// <param name="matrixSize">The size of the matrix.</param>
    /// <returns>The Random Index value.</returns>
    public static double GetRandomIndex(int matrixSize)
    {
        if (matrixSize < RandomIndex.Length)
        {
            return RandomIndex[matrixSize];
        }
        // For sizes > 10, use RI[10] as approximation
        return RandomIndex[^1];
    }

    /// <summary>
    /// Returns a string representation of the consistency ratio.
    /// </summary>
    /// <returns>The CR formatted as a percentage.</returns>
    public override string ToString() => Value.ToString("P2", System.Globalization.CultureInfo.InvariantCulture);
}
