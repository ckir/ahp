namespace AHP.Application.Interfaces;

using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Use case interface for exporting AHP/ANP models.
/// </summary>
public interface IExportModelUseCase
{
    /// <summary>
    /// Exports a model to the specified format.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="options">The export options.</param>
    /// <returns>The export result.</returns>
    Task<ExportResult> Execute(ModelId modelId, ExportOptions options);
}
