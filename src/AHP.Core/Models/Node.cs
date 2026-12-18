namespace AHP.Core.Models;

/// <summary>
/// Represents a decision node (criterion or sub-criterion) in an AHP/ANP model.
/// Nodes are contained within clusters and can have pairwise comparisons.
/// </summary>
public sealed class Node : Element
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Node"/> class.
    /// </summary>
    /// <param name="id">The node identifier.</param>
    /// <param name="name">The node name.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="clusterId">The cluster this node belongs to.</param>
    public Node(ElementId id, string name, string? description, ElementId clusterId)
        : base(id, name, description, clusterId)
    {
        ClusterId = clusterId;
    }

    /// <summary>
    /// Gets the identifier of the cluster this node belongs to.
    /// </summary>
    public ElementId ClusterId { get; }

    /// <summary>
    /// Gets the parent cluster identifier (alias for ClusterId).
    /// </summary>
    public new ElementId? ParentId => ClusterId;
}
