namespace AHP.Core.Models;

/// <summary>
/// Represents an alternative (decision option) in an AHP/ANP model.
/// Alternatives are evaluated against criteria to determine the best choice.
/// </summary>
public sealed class Alternative : Element
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Alternative"/> class.
    /// </summary>
    /// <param name="id">The alternative identifier.</param>
    /// <param name="name">The alternative name.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="clusterId">The cluster this alternative belongs to.</param>
    public Alternative(ElementId id, string name, string? description, ElementId clusterId)
        : base(id, name, description, clusterId)
    {
        ClusterId = clusterId;
    }

    /// <summary>
    /// Gets the identifier of the cluster this alternative belongs to.
    /// </summary>
    public ElementId ClusterId { get; }

    /// <summary>
    /// Gets the parent cluster identifier (alias for ClusterId).
    /// </summary>
    public new ElementId? ParentId => ClusterId;
}
