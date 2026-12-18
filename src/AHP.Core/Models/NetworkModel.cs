namespace AHP.Core.Models;

using AHP.Core.Interfaces;
using System.Collections.Generic;

/// <summary>
/// Represents a network ANP model (Analytic Network Process).
/// Supports feedback loops and interdependencies between clusters.
/// </summary>
public sealed class NetworkModel : Model
{
    private readonly Dictionary<ElementId, PairwiseComparisonMatrix> _comparisonMatrices = new();
    private readonly Dictionary<ElementId, HashSet<ElementId>> _innerDependencies = new();
    private readonly Dictionary<ElementId, HashSet<ElementId>> _outerDependencies = new();
    private readonly List<ElementId> _clusterOrder = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkModel"/> class.
    /// </summary>
    /// <param name="id">The model identifier.</param>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    public NetworkModel(ModelId id, string name, string goal, string? description = null)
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
    /// Gets the read-only dictionary of comparison matrices.
    /// </summary>
    public IReadOnlyDictionary<ElementId, PairwiseComparisonMatrix> ComparisonMatrices => _comparisonMatrices;

    /// <summary>
    /// Gets the inner dependencies (dependencies within a cluster).
    /// </summary>
    public IReadOnlyDictionary<ElementId, IReadOnlySet<ElementId>> InnerDependencies =>
        _innerDependencies.ToDictionary(kvp => kvp.Key, kvp => (IReadOnlySet<ElementId>)kvp.Value);

    /// <summary>
    /// Gets the outer dependencies (dependencies between clusters).
    /// </summary>
    public IReadOnlyDictionary<ElementId, IReadOnlySet<ElementId>> OuterDependencies =>
        _outerDependencies.ToDictionary(kvp => kvp.Key, kvp => (IReadOnlySet<ElementId>)kvp.Value);

    /// <summary>
    /// Gets the cluster order for supermatrix construction.
    /// </summary>
    public IReadOnlyList<ElementId> ClusterOrder => _clusterOrder.AsReadOnly();

    /// <summary>
    /// Adds a cluster to the network model.
    /// </summary>
    /// <param name="clusterId">The cluster identifier.</param>
    /// <param name="position">The position in the cluster order (optional, appends if not specified).</param>
    public void AddCluster(ElementId clusterId, int? position = null)
    {
        if (_clusterOrder.Contains(clusterId))
        {
            throw new ArgumentException($"Cluster {clusterId} already exists in the model.", nameof(clusterId));
        }

        if (position.HasValue && position.Value >= 0 && position.Value <= _clusterOrder.Count)
        {
            _clusterOrder.Insert(position.Value, clusterId);
        }
        else
        {
            _clusterOrder.Add(clusterId);
        }

        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes a cluster from the network model.
    /// </summary>
    /// <param name="clusterId">The cluster identifier.</param>
    /// <returns><see langword="true"/> if the cluster was removed; otherwise, <see langword="false"/>.</returns>
    public bool RemoveCluster(ElementId clusterId)
    {
        var removed = _clusterOrder.Remove(clusterId);
        if (removed)
        {
            _innerDependencies.Remove(clusterId);
            _outerDependencies.Remove(clusterId);
            ModifiedAt = DateTime.UtcNow;
        }
        return removed;
    }

    /// <summary>
    /// Sets an inner dependency (within a cluster).
    /// </summary>
    /// <param name="clusterId">The cluster identifier.</param>
    /// <param name="dependentNodeIds">The nodes that depend on other nodes within the same cluster.</param>
    public void SetInnerDependency(ElementId clusterId, IEnumerable<ElementId> dependentNodeIds)
    {
        _innerDependencies[clusterId] = new HashSet<ElementId>(dependentNodeIds);
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Sets an outer dependency (between clusters).
    /// </summary>
    /// <param name="sourceClusterId">The source cluster identifier.</param>
    /// <param name="targetClusterIds">The target cluster identifiers that the source depends on.</param>
    public void SetOuterDependency(ElementId sourceClusterId, IEnumerable<ElementId> targetClusterIds)
    {
        _outerDependencies[sourceClusterId] = new HashSet<ElementId>(targetClusterIds);
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds or updates a pairwise comparison matrix for a cluster.
    /// </summary>
    /// <param name="clusterId">The cluster identifier.</param>
    /// <param name="matrix">The pairwise comparison matrix.</param>
    public void SetComparisonMatrix(ElementId clusterId, PairwiseComparisonMatrix matrix)
    {
        _comparisonMatrices[clusterId] = matrix;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets the pairwise comparison matrix for the specified cluster.
    /// </summary>
    /// <param name="clusterId">The cluster identifier.</param>
    /// <returns>The comparison matrix if found; otherwise, <see langword="null"/>.</returns>
    public PairwiseComparisonMatrix? GetComparisonMatrix(ElementId clusterId)
    {
        return _comparisonMatrices.TryGetValue(clusterId, out var matrix) ? matrix : null;
    }

    /// <inheritdoc/>
    public override IReadOnlyList<string> Validate()
    {
        var errors = new List<string>();

        if (_clusterOrder.Count == 0)
        {
            errors.Add("At least one cluster is required.");
        }

        if (_clusterOrder.Count < 2)
        {
            errors.Add("ANP model requires at least two clusters for network structure.");
        }

        // Check that each cluster in the order has a corresponding comparison matrix
        foreach (var clusterId in _clusterOrder)
        {
            if (!_comparisonMatrices.ContainsKey(clusterId))
            {
                var cluster = GetElement(clusterId) as Cluster;
                errors.Add($"Missing comparison matrix for cluster: {cluster?.Name ?? clusterId.ToString()}");
            }
        }

        // Validate completeness of matrices
        foreach (var (clusterId, matrix) in _comparisonMatrices)
        {
            if (!matrix.IsComplete)
            {
                var cluster = GetElement(clusterId) as Cluster;
                errors.Add($"Incomplete comparison matrix for cluster {cluster?.Name ?? clusterId.ToString()}: {matrix.Comparisons.Count}/{matrix.Size * (matrix.Size - 1) / 2} comparisons provided.");
            }
        }

        // Check for circular dependencies that could prevent convergence
        // (This is a simplified check - full cycle detection would be more complex)
        foreach (var (sourceId, targets) in _outerDependencies)
        {
            if (targets.Contains(sourceId))
            {
                var source = GetElement(sourceId) as Cluster;
                errors.Add($"Cluster {source?.Name ?? sourceId.ToString()} has a self-dependency, which may prevent convergence.");
            }
        }

        return errors.AsReadOnly();
    }
}
