namespace AHP.Application.DTOs;

using AHP.Core.Models;

/// <summary>
/// Data transfer object for a model.
/// </summary>
/// <param name="Id">The model identifier.</param>
/// <param name="Name">The model name.</param>
/// <param name="Goal">The goal or focus of the decision.</param>
/// <param name="Description">Optional description.</param>
/// <param name="ModelType">The type of model (AHP or ANP).</param>
/// <param name="CreatedAt">The creation date and time.</param>
/// <param name="ModifiedAt">The last modification date and time.</param>
/// <param name="Elements">The elements in the model.</param>
public sealed record ModelDto(
    ModelId Id,
    string Name,
    string Goal,
    string? Description,
    string ModelType,
    DateTime CreatedAt,
    DateTime ModifiedAt,
    IReadOnlyList<ElementDto> Elements);

/// <summary>
/// Data transfer object for an element.
/// </summary>
/// <param name="Id">The element identifier.</param>
/// <param name="Name">The element name.</param>
/// <param name="Description">Optional description.</param>
/// <param name="Type">The element type (Cluster, Node, Alternative).</param>
/// <param name="ParentId">Optional parent element identifier.</param>
public sealed record ElementDto(
    ElementId Id,
    string Name,
    string? Description,
    string Type,
    ElementId? ParentId);
