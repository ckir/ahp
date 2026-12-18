namespace AHP.Solver.Interfaces;

using global::AHP.Core.Models;
using global::AHP.Core.ValueObjects;

/// <summary>
/// Interface for calculating priority vectors from pairwise comparison matrices.
/// </summary>
public interface IPriorityCalculator
{
    /// <summary>
    /// Calculates the priority vector from a pairwise comparison matrix.
    /// </summary>
    /// <param name="matrix">The pairwise comparison matrix.</param>
    /// <returns>The priority vector with weights and consistency information.</returns>
    PriorityVector Calculate(PairwiseComparisonMatrix matrix);
}
