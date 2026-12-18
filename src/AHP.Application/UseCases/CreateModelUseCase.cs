namespace AHP.Application.UseCases;

using AHP.Application.DTOs;
using AHP.Application.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Use case for creating a new AHP/ANP model.
/// </summary>
public sealed class CreateModelUseCase : ICreateModelUseCase
{
    private readonly IModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateModelUseCase"/> class.
    /// </summary>
    /// <param name="repository">The model repository.</param>
    public CreateModelUseCase(IModelRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Creates a new hierarchical AHP model.
    /// </summary>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    /// <returns>The created hierarchical model.</returns>
    public async Task<HierarchicalModel> CreateHierarchicalAsync(string name, string goal, string? description = null)
    {
        var model = new HierarchicalModel(ModelId.New(), name, goal, description);
        await _repository.SaveAsync(model);
        return model;
    }

    /// <summary>
    /// Creates a new network ANP model.
    /// </summary>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    /// <returns>The created network model.</returns>
    public async Task<NetworkModel> CreateNetworkAsync(string name, string goal, string? description = null)
    {
        var model = new NetworkModel(ModelId.New(), name, goal, description);
        await _repository.SaveAsync(model);
        return model;
    }
}
