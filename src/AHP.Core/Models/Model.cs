namespace AHP.Core.Models;

using AHP.Core.Interfaces;
using System.Collections.Generic;

/// <summary>
/// Abstract base class for AHP/ANP models.
/// </summary>
public abstract class Model : IModel
{
    private readonly Dictionary<ElementId, IElement> _elements = new();
    private readonly List<ElementId> _elementOrder = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="Model"/> class.
    /// </summary>
    /// <param name="id">The model identifier.</param>
    /// <param name="name">The model name.</param>
    /// <param name="goal">The goal or focus of the decision.</param>
    /// <param name="description">Optional description.</param>
    protected Model(ModelId id, string name, string goal, string? description = null)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Goal = goal ?? throw new ArgumentNullException(nameof(goal));
        Description = description;
        CreatedAt = DateTime.UtcNow;
        ModifiedAt = DateTime.UtcNow;
    }

    /// <inheritdoc/>
    public ModelId Id { get; }

    /// <inheritdoc/>
    public string Name { get; }

    /// <inheritdoc/>
    public string Goal { get; }

    /// <inheritdoc/>
    public string? Description { get; }

    /// <inheritdoc/>
    public DateTime CreatedAt { get; protected set; }

    /// <inheritdoc/>
    public DateTime ModifiedAt { get; protected set; }

    /// <inheritdoc/>
    public abstract IReadOnlyList<string> Validate();

    /// <inheritdoc/>
    public IEnumerable<IElement> GetAllElements() => _elements.Values;

    /// <inheritdoc/>
    public IElement? GetElement(ElementId elementId) => _elements.TryGetValue(elementId, out var element) ? element : null;

    /// <summary>
    /// Adds an element to the model.
    /// </summary>
    /// <param name="element">The element to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="element"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when an element with the same ID already exists.</exception>
    protected void AddElement(IElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (_elements.ContainsKey(element.Id))
        {
            throw new InvalidOperationException($"Element with ID {element.Id} already exists in the model.");
        }

        _elements[element.Id] = element;
        _elementOrder.Add(element.Id);
        ModifiedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Removes an element from the model.
    /// </summary>
    /// <param name="elementId">The identifier of the element to remove.</param>
    /// <returns><see langword="true"/> if the element was removed; otherwise, <see langword="false"/>.</returns>
    protected bool RemoveElement(ElementId elementId)
    {
        if (_elements.Remove(elementId))
        {
            _elementOrder.Remove(elementId);
            ModifiedAt = DateTime.UtcNow;
            return true;
        }
        return false;
    }

    /// <summary>
    /// Gets the elements in the order they were added.
    /// </summary>
    /// <returns>Elements in insertion order.</returns>
    protected IReadOnlyList<IElement> GetElementsInOrder()
    {
        return _elementOrder.Select(id => _elements[id]).ToList();
    }
}
