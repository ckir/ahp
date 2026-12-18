namespace AHP.Application.Interfaces;

using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Service interface for importing AHP/ANP models from various formats.
/// </summary>
public interface IImportService
{
    /// <summary>
    /// Imports a model from a file.
    /// </summary>
    /// <param name="filePath">The path to the file to import.</param>
    /// <returns>The imported model.</returns>
    Task<IModel> ImportAsync(string filePath);

    /// <summary>
    /// Imports a model from JSON string.
    /// </summary>
    /// <param name="json">The JSON string containing the model.</param>
    /// <returns>The imported model.</returns>
    Task<IModel> ImportFromJsonAsync(string json);
}

/// <summary>
/// Represents the result of an import operation.
/// </summary>
/// <param name="Model">The imported model.</param>
/// <param name="Success">Whether the import was successful.</param>
/// <param name="ErrorMessage">Error message if import failed.</param>
public sealed record ImportResult(
    IModel? Model,
    bool Success = true,
    string? ErrorMessage = null);
