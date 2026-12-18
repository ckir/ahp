namespace AHP.Core.Models;

using System.Collections.Generic;

/// <summary>
/// Represents a cluster (group) of nodes in an AHP/ANP model.
/// In AHP, clusters represent levels (criteria, sub-criteria, alternatives).
/// In ANP, clusters can have inner and outer dependencies.
/// </summary>
public sealed class Cluster : Element
{
    private readonly List<ElementId> _nodeIds = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="Cluster"/> class.
    /// </summary>
    /// <param name="id">The cluster identifier.</param>
    /// <param name="name">The cluster name.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="parentId">Optional parent cluster identifier.</param>
    public Cluster(ElementId id, string name, string? description = null, ElementId? parentId = null)
        : base(id, name, description, parentId)
    {
    }

    /// <summary>
    /// Gets the read-only list of node identifiers in this cluster.
    /// </summary>
    public IReadOnlyList<ElementId> NodeIds => _nodeIds.AsReadOnly();

    /// <summary>
    /// Adds a node to this cluster.
    /// </summary>
    /// <param name="nodeId">The node identifier to add.</param>
    /// <exception cref="ArgumentException">Thrown when the node is already in this cluster.</exception>
    public void AddNode(ElementId nodeId)
    {
        if (_nodeIds.Contains(nodeId))
        {
            throw new ArgumentException($"Node {nodeId} is already in this cluster.", nameof(nodeId));
        }
        _nodeIds.Add(nodeId);
    }

    /// <summary>
    /// Removes a node from this cluster.
    /// </summary>
    /// <param name="nodeId">The node identifier to remove.</param>
    /// <returns><see langword="true"/> if the node was removed; otherwise, <see langword="false"/>.</returns>
    public bool RemoveNode(ElementId nodeId) => _nodeIds.Remove(nodeId);

    /// <summary>
    /// Gets the number of nodes in this cluster.
    /// </summary>
    public int NodeCount => _nodeIds.Count;
}
