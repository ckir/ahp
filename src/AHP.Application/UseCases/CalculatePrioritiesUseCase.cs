namespace AHP.Application.UseCases;

using AHP.Application.DTOs;
using AHP.Application.Interfaces;
using AHP.Application.Validators;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Solver.AHP;
using AHP.Solver.Interfaces;
using FluentValidation;

/// <summary>
/// Use case for calculating priorities from an AHP/ANP model.
/// </summary>
public sealed class CalculatePrioritiesUseCase : ICalculatePrioritiesUseCase
{
    private readonly IPriorityCalculator _priorityCalculator;
    private readonly INetworkPriorityCalculator _networkCalculator;
    private readonly ISensitivityAnalyzer _sensitivityAnalyzer;
    private readonly IModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="CalculatePrioritiesUseCase"/> class.
    /// </summary>
    /// <param name="priorityCalculator">The AHP priority calculator.</param>
    /// <param name="networkCalculator">The ANP network priority calculator.</param>
    /// <param name="sensitivityAnalyzer">The sensitivity analyzer.</param>
    /// <param name="repository">The model repository.</param>
    public CalculatePrioritiesUseCase(
        IPriorityCalculator priorityCalculator,
        INetworkPriorityCalculator networkCalculator,
        ISensitivityAnalyzer sensitivityAnalyzer,
        IModelRepository repository)
    {
        _priorityCalculator = priorityCalculator ?? throw new ArgumentNullException(nameof(priorityCalculator));
        _networkCalculator = networkCalculator ?? throw new ArgumentNullException(nameof(networkCalculator));
        _sensitivityAnalyzer = sensitivityAnalyzer ?? throw new ArgumentNullException(nameof(sensitivityAnalyzer));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Executes the priority calculation for the specified model.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <returns>The priority calculation result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the model is not found.</exception>
    /// <exception cref="ValidationException">Thrown when the model validation fails.</exception>
    public async Task<PriorityCalculationResult> Execute(ModelId modelId)
    {
        var model = await _repository.GetById(modelId);
        if (model == null)
        {
            throw new InvalidOperationException($"Model with ID {modelId} not found.");
        }

        var validator = GetValidator(model);
        var validationResult = validator.Validate(model);
        if (!validationResult.IsValid)
        {
            throw new ValidationException(validationResult.Errors);
        }

        return model switch
        {
            HierarchicalModel hm => CalculateHierarchical(hm),
            NetworkModel nm => await CalculateNetwork(nm),
            _ => throw new NotSupportedException($"Model type {model.GetType().Name} is not supported.")
        };
    }

    private PriorityCalculationResult CalculateHierarchical(HierarchicalModel model)
    {
        var criteriaWeights = new List<PriorityVectorDto>();
        var alternativeWeights = new List<PriorityVectorDto>();
        var consistencyRatios = new List<ConsistencyRatioDto>();
        bool allConverged = true;

        // Calculate criteria weights (Goal -> Criteria)
        if (model.CriteriaClusterId.HasValue && model.ComparisonMatrices.TryGetValue(model.CriteriaClusterId.Value, out var goalMatrix))
        {
            var result = _priorityCalculator.Calculate(goalMatrix);
            var criteriaNodes = model.CriteriaIds.Select(id => model.GetElement(id) as Node).Where(n => n != null).ToList();

            for (int i = 0; i < criteriaNodes.Count && i < result.Weights.Count; i++)
            {
                criteriaWeights.Add(new PriorityVectorDto(
                    criteriaNodes[i]!.Id,
                    criteriaNodes[i]!.Name,
                    result.Weights[i].Value,
                    i + 1));
            }
            consistencyRatios.Add(new ConsistencyRatioDto(
                model.CriteriaClusterId.Value,
                result.ConsistencyRatio.Value,
                result.ConsistencyRatio.IsAcceptable));
            allConverged &= result.Converged;
        }

        // Calculate alternative weights for each criterion
        var alternativeRanks = new Dictionary<ElementId, int>();
        foreach (var criteriaId in model.CriteriaIds)
        {
            if (model.ComparisonMatrices.TryGetValue(criteriaId, out var altMatrix))
            {
                var result = _priorityCalculator.Calculate(altMatrix);
                var alternatives = model.AlternativeIds.Select(id => model.GetElement(id) as Alternative).Where(a => a != null).ToList();

                for (int i = 0; i < alternatives.Count && i < result.Weights.Count; i++)
                {
                    var alt = alternatives[i]!;
                    if (!alternativeRanks.ContainsKey(alt.Id))
                    {
                        alternativeRanks[alt.Id] = 0;
                    }
                    alternativeRanks[alt.Id] += i + 1; // Sum of ranks across criteria
                }

                consistencyRatios.Add(new ConsistencyRatioDto(
                    criteriaId,
                    result.ConsistencyRatio.Value,
                    result.ConsistencyRatio.IsAcceptable));
                allConverged &= result.Converged;
            }
        }

        // Compute final alternative weights (simplified: average rank)
        var sortedAlternatives = alternativeRanks
            .OrderBy(kvp => kvp.Value)
            .Select((kvp, index) =>
            {
                var alt = model.GetElement(kvp.Key) as Alternative;
                return new PriorityVectorDto(kvp.Key, alt?.Name ?? kvp.Key.ToString(), 1.0 / (index + 1), index + 1);
            })
            .ToList();

        // Normalize weights
        double totalWeight = sortedAlternatives.Sum(a => a.Weight);
        alternativeWeights = sortedAlternatives
            .Select(a => a with { Weight = a.Weight / totalWeight })
            .ToList();

        return new PriorityCalculationResult(
            model.Id,
            criteriaWeights.AsReadOnly(),
            alternativeWeights.AsReadOnly(),
            consistencyRatios.AsReadOnly(),
            allConverged,
            DateTime.UtcNow);
    }

    private async Task<PriorityCalculationResult> CalculateNetwork(NetworkModel model)
    {
        var limitPriorities = _networkCalculator.CalculateLimitPriorities(model);

        var criteriaWeights = new List<PriorityVectorDto>();
        var alternativeWeights = new List<PriorityVectorDto>();
        var consistencyRatios = new List<ConsistencyRatioDto>();
        bool allConverged = true;

        foreach (var (clusterId, priorityVector) in limitPriorities)
        {
            var cluster = model.GetElement(clusterId) as Cluster;
            var nodes = cluster?.NodeIds.Select(id => model.GetElement(id) as Node).Where(n => n != null).ToList() ?? new();

            for (int i = 0; i < nodes.Count && i < priorityVector.Weights.Count; i++)
            {
                criteriaWeights.Add(new PriorityVectorDto(
                    nodes[i]!.Id,
                    nodes[i]!.Name,
                    priorityVector.Weights[i].Value,
                    i + 1));
            }
            consistencyRatios.Add(new ConsistencyRatioDto(
                clusterId,
                priorityVector.ConsistencyRatio.Value,
                priorityVector.ConsistencyRatio.IsAcceptable));
            allConverged &= priorityVector.Converged;
        }

        return new PriorityCalculationResult(
            model.Id,
            criteriaWeights.AsReadOnly(),
            alternativeWeights.AsReadOnly(),
            consistencyRatios.AsReadOnly(),
            allConverged,
            DateTime.UtcNow);
    }

    private static IValidator<IModel> GetValidator(IModel model)
    {
        return model switch
        {
            HierarchicalModel => new HierarchicalModelValidator(),
            NetworkModel => new NetworkModelValidator(),
            _ => new ModelValidator()
        };
    }
}
