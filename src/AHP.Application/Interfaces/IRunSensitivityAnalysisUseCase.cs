namespace AHP.Application.Interfaces;

using AHP.Application.DTOs;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Solver.Interfaces;

/// <summary>
/// Use case interface for running sensitivity analysis on AHP models.
/// </summary>
public interface IRunSensitivityAnalysisUseCase
{
    /// <summary>
    /// Executes sensitivity analysis for the specified element in a model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="targetElementId">The element to analyze.</param>
    /// <param name="perturbationRange">The perturbation range (default: 0.1 = ±10%).</param>
    /// <returns>The sensitivity analysis result.</returns>
    Task<SensitivityResult> Execute(ModelId modelId, ElementId targetElementId, double perturbationRange = 0.1);
}
