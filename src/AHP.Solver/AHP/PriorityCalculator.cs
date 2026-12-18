namespace AHP.Solver.AHP;

using global::AHP.Core.Models;
using global::AHP.Core.ValueObjects;
using global::AHP.Solver.Eigen;
using global::AHP.Solver.Interfaces;

/// <summary>
/// Calculates priority vectors from pairwise comparison matrices.
/// </summary>
public sealed class PriorityCalculator : IPriorityCalculator
{
    /// <summary>
    /// Calculates the priority vector from a pairwise comparison matrix.
    /// </summary>
    /// <param name="matrix">The pairwise comparison matrix.</param>
    /// <returns>The <see cref="PriorityVector"/> with weights and consistency information.</returns>
    public PriorityVector Calculate(PairwiseComparisonMatrix matrix)
    {
        var array = matrix.ToArray();
        var eigenResult = PowerIteration.Compute(array);
        var consistency = new ConsistencyAnalyzer().Analyze(matrix);

        var weights = new Weight[eigenResult.Eigenvector.Length];
        for (int i = 0; i < weights.Length; i++)
        {
            weights[i] = Weight.FromDouble(eigenResult.Eigenvector[i]);
        }

        return new PriorityVector(weights, consistency, eigenResult.Converged);
    }
}
