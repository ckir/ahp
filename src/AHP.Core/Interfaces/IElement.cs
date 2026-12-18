namespace AHP.Core.Interfaces;

using AHP.Core.Models;

/// <summary>
/// Base interface for all elements in an AHP/ANP model (clusters, nodes, alternatives).
/// </summary>
public interface IElement
{
    /// <summary>
    /// Gets the unique identifier of the element.
    /// </summary>
    ElementId Id { get; }

    /// <summary>
    /// Gets the name of the element.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the optional description of the element.
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// Gets the parent element identifier, if any.
    /// </summary>
    ElementId? ParentId { get; }
}
