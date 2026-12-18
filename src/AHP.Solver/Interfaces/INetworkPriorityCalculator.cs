namespace AHP.Solver.Interfaces;

using global::AHP.Core.Models;
using global::AHP.Core.ValueObjects;

/// <summary>
/// Interface for calculating priorities in ANP network models.
/// </summary>
public interface INetworkPriorityCalculator
{
    /// <summary>
    /// Calculates the limit priorities for a network model using the supermatrix method.
    /// </summary>
    /// <param name="model">The network model.</param>
    /// <returns>The limit priority vectors for each cluster.</returns>
    IReadOnlyDictionary<ElementId, PriorityVector> CalculateLimitPriorities(NetworkModel model);
}
