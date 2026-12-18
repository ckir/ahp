namespace AHP.Core.Models;

using AHP.Core.Interfaces;

/// <summary>
/// Base class for all elements in an AHP/ANP model.
/// </summary>
public abstract class Element : IElement
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Element"/> class.
    /// </summary>
    /// <param name="id">The element identifier.</param>
    /// <param name="name">The element name.</param>
    /// <param name="description">Optional description.</param>
    /// <param name="parentId">Optional parent element identifier.</param>
    protected Element(ElementId id, string name, string? description = null, ElementId? parentId = null)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description;
        ParentId = parentId;
    }

    /// <inheritdoc/>
    public ElementId Id { get; }

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string? Description { get; }

    /// <inheritdoc/>
    public ElementId? ParentId { get; }
}
