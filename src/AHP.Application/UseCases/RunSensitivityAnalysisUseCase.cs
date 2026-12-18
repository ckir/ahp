namespace AHP.Application.UseCases;

using AHP.Application.DTOs;
using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Solver.Interfaces;

/// <summary>
/// Use case for running sensitivity analysis on an AHP model.
/// </summary>
public sealed class RunSensitivityAnalysisUseCase : IRunSensitivityAnalysisUseCase
{
    private readonly ISensitivityAnalyzer _sensitivityAnalyzer;
    private readonly IModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="RunSensitivityAnalysisUseCase"/> class.
    /// </summary>
    /// <param name="sensitivityAnalyzer">The sensitivity analyzer.</param>
    /// <param name="repository">The model repository.</param>
    public RunSensitivityAnalysisUseCase(
        ISensitivityAnalyzer sensitivityAnalyzer,
        IModelRepository repository)
    {
        _sensitivityAnalyzer = sensitivityAnalyzer ?? throw new ArgumentNullException(nameof(sensitivityAnalyzer));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Executes sensitivity analysis for the specified element in a model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="targetElementId">The element to analyze.</param>
    /// <param name="perturbationRange">The perturbation range (default: 0.1 = ±10%).</param>
    /// <returns>The sensitivity analysis result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the model is not found or is not hierarchical.</exception>
    public async Task<SensitivityResult> Execute(
        ModelId modelId,
        ElementId targetElementId,
        double perturbationRange = 0.1)
    {
        var model = await _repository.GetById(modelId);
        if (model == null)
        {
            throw new InvalidOperationException($"Model with ID {modelId} not found.");
        }

        if (model is not HierarchicalModel hierarchicalModel)
        {
            throw new InvalidOperationException("Sensitivity analysis is only supported for hierarchical models.");
        }

        var targetElement = hierarchicalModel.GetElement(targetElementId);
        if (targetElement == null)
        {
            throw new InvalidOperationException($"Element {targetElementId} not found in model.");
        }

        return _sensitivityAnalyzer.Analyze(hierarchicalModel, targetElementId, perturbationRange);
    }
}
