namespace AHP.Core.Models;

using AHP.Core.Interfaces;
using System.Collections.Generic;

/// <summary>
/// Represents a hierarchical AHP model (Analytic Hierarchy Process).
/// Structure: Goal → Criteria → Sub-criteria → ... → Alternatives
/// </summary>
public sealed class HierarchicalModel : Model
{
    private readonly Dictionary<ElementId, PairwiseComparisonMatrix> _comparisonMatrices = new();
    private readonly List<ElementId> _criteriaIds = new();
    private readonly List<ElementId> _alternativeIds = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="HierarchicalModel"/> class.
    /// </summary>
    /// <param name="id">The model identifier.</param>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    public HierarchicalModel(ModelId id, string name, string goal, string? description = null)
        : base(id, name, goal, description)
    {
    }

    /// <summary>
    /// Adds an element to the model (for testing and construction).
    /// </summary>
    /// <param name="element">The element to add.</param>
    public new void AddElement(IElement element)
    {
        base.AddElement(element);
    }

    /// <summary>
    /// Gets the criteria cluster identifier.
    /// </summary>
    public ElementId? CriteriaClusterId { get; private set; }

    /// <summary>
    /// Gets the alternatives cluster identifier.
    /// </summary>
    public ElementId? AlternativesClusterId { get; private set; }

    /// <summary>
    /// Gets the read-only list of criteria identifiers in priority order.
    /// </summary>
    public IReadOnlyList<ElementId> CriteriaIds => _criteriaIds.AsReadOnly();

    /// <summary>
    /// Gets the read-only list of alternative identifiers.
    /// </summary>
    public IReadOnlyList<ElementId> AlternativeIds => _alternativeIds.AsReadOnly();

    /// <summary>
    /// Gets the read-only dictionary of comparison matrices.
    /// </summary>
    public IReadOnlyDictionary<ElementId, PairwiseComparisonMatrix> ComparisonMatrices => _comparisonMatrices;

    /// <summary>
    /// Sets the criteria cluster for this model.
    /// </summary>
    /// <param name="clusterId">The criteria cluster identifier.</param>
    /// <param name="criteriaIds">The criteria node identifiers in order.</param>
    public void SetCriteriaCluster(ElementId clusterId, IEnumerable<ElementId> criteriaIds)
    {
        CriteriaClusterId = clusterId;
        _criteriaIds.Clear();
        _criteriaIds.AddRange(criteriaIds);
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets the alternatives cluster for this model.
    /// </summary>
    /// <param name="clusterId">The alternatives cluster identifier.</param>
    /// <param name="alternativeIds">The alternative identifiers in order.</param>
    public void SetAlternativesCluster(ElementId clusterId, IEnumerable<ElementId> alternativeIds)
    {
        AlternativesClusterId = clusterId;
        _alternativeIds.Clear();
        _alternativeIds.AddRange(alternativeIds);
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds or updates a pairwise comparison matrix for a set of elements.
    /// </summary>
    /// <param name="parentElementId">The identifier of the parent element (criteria or goal).</param>
    /// <param name="matrix">The pairwise comparison matrix.</param>
    public void SetComparisonMatrix(ElementId parentElementId, PairwiseComparisonMatrix matrix)
    {
        _comparisonMatrices[parentElementId] = matrix;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the pairwise comparison matrix for the specified parent element.
    /// </summary>
    /// <param name="parentElementId">The parent element identifier.</param>
    /// <returns>The comparison matrix if found; otherwise, <see langword="null"/>.</returns>
    public PairwiseComparisonMatrix? GetComparisonMatrix(ElementId parentElementId)
    {
        return _comparisonMatrices.TryGetValue(parentElementId, out var matrix) ? matrix : null;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (CriteriaClusterId == null)
        {
            errors.Add("Criteria cluster is not defined.");
        }

        if (AlternativesClusterId == null)
        {
            errors.Add("Alternatives cluster is not defined.");
        }

        if (_criteriaIds.Count == 0)
        {
            errors.Add("At least one criterion is required.");
        }

        if (_alternativeIds.Count == 0)
        {
            errors.Add("At least one alternative is required.");
        }

        // Check that all criteria have comparison matrices
        foreach (var criteriaId in _criteriaIds)
        {
            if (!_comparisonMatrices.ContainsKey(criteriaId))
            {
                var criteria = GetElement(criteriaId) as Node;
                errors.Add($"Missing comparison matrix for criterion: {criteria?.Name ?? criteriaId.ToString()}");
            }
        }

        // Check that goal has comparison matrix for criteria
        if (!_comparisonMatrices.ContainsKey(CriteriaClusterId ?? ElementId.New()))
        {
            errors.Add("Missing comparison matrix for goal (criteria level).");
        }

        // Check that each criterion has comparison matrix for alternatives
        foreach (var criteriaId in _criteriaIds)
        {
            if (!_comparisonMatrices.ContainsKey(criteriaId))
            {
                var criteria = GetElement(criteriaId) as Node;
                errors.Add($"Missing comparison matrix for alternatives under criterion: {criteria?.Name ?? criteriaId.ToString()}");
            }
        }

        // Validate completeness of matrices
        foreach (var (parentId, matrix) in _comparisonMatrices)
        {
            if (!matrix.IsComplete)
            {
                var parent = GetElement(parentId);
                errors.Add($"Incomplete comparison matrix for {parent?.Name ?? parentId.ToString()}: {matrix.Comparisons.Count}/{matrix.Size * (matrix.Size - 1) / 2} comparisons provided.");
            }
        }

        return errors.AsReadOnly();
    }
}
