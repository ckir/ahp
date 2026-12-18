namespace AHP.Application.Interfaces;

using AHP.Core.Models;

/// <summary>
/// Use case interface for creating new AHP/ANP models.
/// </summary>
public interface ICreateModelUseCase
{
    /// <summary>
    /// Creates a new hierarchical AHP model.
    /// </summary>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    /// <returns>The created hierarchical model.</returns>
    Task<HierarchicalModel> CreateHierarchicalAsync(string name, string goal, string? description = null);

    /// <summary>
    /// Creates a new network ANP model.
    /// </summary>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    /// <returns>The created network model.</returns>
    Task<NetworkModel> CreateNetworkAsync(string name, string goal, string? description = null);
}
