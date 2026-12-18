namespace AHP.Solver.AHP;

using global::AHP.Core.Models;
using global::AHP.Solver.Eigen;

/// <summary>
/// Analyzes the consistency of pairwise comparison matrices.
/// </summary>
public sealed class ConsistencyAnalyzer
{
    /// <summary>
    /// Analyzes the consistency of a pairwise comparison matrix.
    /// </summary>
    /// <param name="matrix">The matrix to analyze.</param>
    /// <returns>The <see cref="ConsistencyRatio"/> for the matrix.</returns>
    /// <remarks>
    /// The consistency ratio is calculated as CR = CI / RI where:
    /// - CI (Consistency Index) = (λ_max - n) / (n - 1)
    /// - RI (Random Index) is Saaty's precomputed value for the matrix size
    /// A CR ≤ 0.1 is generally considered acceptable.
    /// </remarks>
    public ConsistencyRatio Analyze(PairwiseComparisonMatrix matrix)
    {
        if (matrix.Size < 3)
        {
            // For 2x2 matrices, consistency is always perfect
            return new ConsistencyRatio(0.0);
        }

        var array = matrix.ToArray();
        var eigenResult = PowerIteration.Compute(array);
        var lambdaMax = eigenResult.Eigenvalue;
        var ci = (lambdaMax - matrix.Size) / (matrix.Size - 1);
        var ri = ConsistencyRatio.GetRandomIndex(matrix.Size);
        var cr = ri > 0 ? ci / ri : 0.0;

        return new ConsistencyRatio(cr);
    }
}
