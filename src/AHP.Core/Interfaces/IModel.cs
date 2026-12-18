namespace AHP.Core.Interfaces;

using AHP.Core.Models;

/// <summary>
/// Base interface for AHP/ANP models.
/// </summary>
public interface IModel
{
    /// <summary>
    /// Gets the unique identifier of the model.
    /// </summary>
    ModelId Id { get; }

    /// <summary>
    /// Gets the name of the model.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the goal or focus of the decision model.
    /// </summary>
    string Goal { get; }

    /// <summary>
    /// Gets the optional description of the model.
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// Gets the date and time when the model was created.
    /// </summary>
    DateTime CreatedAt { get; }

    /// <summary>
    /// Gets the date and time when the model was last modified.
    /// </summary>
    DateTime ModifiedAt { get; }

    /// <summary>
    /// Validates the model structure and returns any validation errors.
    /// </summary>
    /// <returns>A collection of validation error messages. Empty if valid.</returns>
    IReadOnlyList<string> Validate();

    /// <summary>
    /// Gets all elements in the model.
    /// </summary>
    /// <returns>All elements in the model.</returns>
    IEnumerable<IElement> GetAllElements();

    /// <summary>
    /// Gets an element by its identifier.
    /// </summary>
    /// <param name="elementId">The element identifier.</param>
    /// <returns>The element if found; otherwise, <see langword="null"/>.</returns>
    IElement? GetElement(ElementId elementId);
}
