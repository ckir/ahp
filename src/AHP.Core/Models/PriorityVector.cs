namespace AHP.Core.Models;

using AHP.Core.ValueObjects;

/// <summary>
/// Represents the priority vector (eigenvector) derived from a pairwise comparison matrix.
/// </summary>
/// <param name="Weights">The priority weights for each element (normalized to sum to 1).</param>
/// <param name="ConsistencyRatio">The consistency ratio of the source matrix.</param>
/// <param name="Converged">Whether the eigenvalue computation converged.</param>
public readonly record struct PriorityVector(
    IReadOnlyList<Weight> Weights,
    ConsistencyRatio ConsistencyRatio,
    bool Converged)
{
    /// <summary>
    /// Gets the number of elements in the priority vector.
    /// </summary>
    public int Count => Weights.Count;

    /// <summary>
    /// Gets the weight at the specified index.
    /// </summary>
    /// <param name="index">The element index.</param>
    /// <returns>The weight at the specified index.</returns>
    /// <exception cref="IndexOutOfRangeException">Thrown when index is out of range.</exception>
    public Weight this[int index] => Weights[index];

    /// <summary>
    /// Gets the index of the element with the highest priority.
    /// </summary>
    /// <returns>The index of the maximum weight, or -1 if empty.</returns>
    public int GetTopRankedIndex()
    {
        if (Weights.Count == 0) return -1;

        int maxIndex = 0;
        double maxValue = Weights[0].Value;

        for (int i = 1; i < Weights.Count; i++)
        {
            if (Weights[i].Value > maxValue)
            {
                maxValue = Weights[i].Value;
                maxIndex = i;
            }
        }

        return maxIndex;
    }

    /// <summary>
    /// Returns the weights as an array of doubles.
    /// </summary>
    /// <returns>Array of weight values.</returns>
    public double[] ToArray() => Weights.Select(w => w.Value).ToArray();

    /// <summary>
    /// Returns a string representation of the priority vector.
    /// </summary>
    /// <returns>Formatted string showing weights and consistency.</returns>
    public override string ToString()
    {
        var weightsStr = string.Join(", ", Weights.Select((w, i) => $"{i}: {w:P4}"));
        return $"PriorityVector[{Count}] {{ {weightsStr} }} | CR: {ConsistencyRatio} | Converged: {Converged}";
    }
}
