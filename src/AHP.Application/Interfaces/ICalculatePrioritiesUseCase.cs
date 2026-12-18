namespace AHP.Application.Interfaces;

using AHP.Application.DTOs;
using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Use case interface for calculating priorities from AHP/ANP models.
/// </summary>
public interface ICalculatePrioritiesUseCase
{
    /// <summary>
    /// Calculates priorities for the specified model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <returns>The priority calculation result.</returns>
    Task<PriorityCalculationResult> Execute(ModelId modelId);
}
