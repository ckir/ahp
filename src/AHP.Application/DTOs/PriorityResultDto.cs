namespace AHP.Application.DTOs;

using AHP.Core.Models;

/// <summary>
/// Data transfer object for priority calculation results.
/// </summary>
/// <param name="ModelId">The model identifier.</param>
/// <param name="CriteriaWeights">The criteria weights.</param>
/// <param name="AlternativeWeights">The alternative weights.</param>
/// <param name="ConsistencyRatios">The consistency ratios for each matrix.</param>
/// <param name="Converged">Whether the calculation converged.</param>
/// <param name="CalculatedAt">The calculation date and time.</param>
public sealed record PriorityCalculationResult(
    ModelId ModelId,
    IReadOnlyList<PriorityVectorDto> CriteriaWeights,
    IReadOnlyList<PriorityVectorDto> AlternativeWeights,
    IReadOnlyList<ConsistencyRatioDto> ConsistencyRatios,
    bool Converged,
    DateTime CalculatedAt);

/// <summary>
/// Data transfer object for a priority vector.
/// </summary>
/// <param name="ElementId">The element identifier.</param>
/// <param name="ElementName">The element name.</param>
/// <param name="Weight">The priority weight.</param>
/// <param name="Rank">The rank (1 = highest priority).</param>
public sealed record PriorityVectorDto(
    ElementId ElementId,
    string ElementName,
    double Weight,
    int Rank);

/// <summary>
/// Data transfer object for a consistency ratio.
/// </summary>
/// <param name="MatrixId">The matrix identifier (parent element).</param>
/// <param name="Value">The consistency ratio value.</param>
/// <param name="IsAcceptable">Whether the CR is acceptable (≤ 0.1).</param>
public sealed record ConsistencyRatioDto(
    ElementId MatrixId,
    double Value,
    bool IsAcceptable);
