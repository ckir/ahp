namespace AHP.Application.Interfaces;

using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Repository interface for persisting and retrieving AHP/ANP models.
/// </summary>
public interface IModelRepository
{
    /// <summary>
    /// Gets a model by its identifier.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <returns>The model if found; otherwise, <see langword="null"/>.</returns>
    Task<IModel?> GetById(ModelId modelId);

    /// <summary>
    /// Gets all models.
    /// </summary>
    /// <returns>A collection of all models.</returns>
    Task<IReadOnlyList<IModel>> GetAllAsync();

    /// <summary>
    /// Saves a model.
    /// </summary>
    /// <param name="model">The model to save.</param>
    Task SaveAsync(IModel model);

    /// <summary>
    /// Deletes a model by its identifier.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <returns><see langword="true"/> if the model was deleted; otherwise, <see langword="false"/>.</returns>
    Task<bool> DeleteAsync(ModelId modelId);
}
