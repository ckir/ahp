namespace AHP.Application.Interfaces;

using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Service interface for exporting AHP/ANP models to various formats.
/// </summary>
public interface IExportService
{
    /// <summary>
    /// Exports a model to the specified format.
    /// </summary>
    /// <param name="model">The model to export.</param>
    /// <param name="options">The export options.</param>
    /// <returns>The export result containing the file path and format.</returns>
    Task<ExportResult> ExportAsync(IModel model, ExportOptions options);
}

/// <summary>
/// Represents the result of an export operation.
/// </summary>
/// <param name="FilePath">The path to the exported file.</param>
/// <param name="Format">The export format.</param>
/// <param name="Success">Whether the export was successful.</param>
/// <param name="ErrorMessage">Error message if export failed.</param>
public sealed record ExportResult(
    string FilePath,
    ExportFormat Format,
    bool Success = true,
    string? ErrorMessage = null);

/// <summary>
/// Supported export formats.
/// </summary>
public enum ExportFormat
{
    /// <summary>
    /// JSON format with full model data and results.
    /// </summary>
    Json,

    /// <summary>
    /// PDF report format.
    /// </summary>
    Pdf
}

/// <summary>
/// Options for exporting a model.
/// </summary>
/// <param name="Format">The export format.</param>
/// <param name="OutputPath">Optional custom output path.</param>
/// <param name="IncludeResults">Whether to include calculation results.</param>
/// <param name="ReportTemplate">The report template to use (for PDF).</param>
public sealed record ExportOptions(
    ExportFormat Format,
    string? OutputPath = null,
    bool IncludeResults = true,
    ReportTemplate ReportTemplate = ReportTemplate.Summary);

/// <summary>
/// Available report templates for PDF export.
/// </summary>
public enum ReportTemplate
{
    /// <summary>
    /// Summary report with key results.
    /// </summary>
    Summary,

    /// <summary>
    /// Detailed report with all matrices and calculations.
    /// </summary>
    Detailed,

    /// <summary>
    /// Sensitivity analysis report.
    /// </summary>
    Sensitivity
}
