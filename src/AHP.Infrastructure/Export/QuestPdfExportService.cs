namespace AHP.Infrastructure.Export;

using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Infrastructure.Export.ReportTemplates;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

/// <summary>
/// QuestPDF-based export service for generating PDF reports.
/// </summary>
public sealed class QuestPdfExportService : IExportService
{
    /// <summary>
    /// Initializes a new instance of the <see cref="QuestPdfExportService"/> class.
    /// </summary>
    public QuestPdfExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /// <inheritdoc/>
    public async Task<ExportResult> ExportAsync(IModel model, ExportOptions options)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(options);

        try
        {
            IDocument document = options.ReportTemplate switch
            {
                ReportTemplate.Summary => new SummaryReport(model),
                ReportTemplate.Detailed => new DetailedReport(model),
                ReportTemplate.Sensitivity => new SensitivityReport(model),
                _ => throw new ArgumentOutOfRangeException(nameof(options.ReportTemplate), $"Unknown report template: {options.ReportTemplate}")
            };

            var outputPath = options.OutputPath ?? Path.Combine(Path.GetTempPath(), $"{model.Name}_{options.ReportTemplate}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf");
            
            // Ensure directory exists
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            document.GeneratePdf(outputPath);

            return new ExportResult(outputPath, ExportFormat.Pdf, true);
        }
        catch (Exception ex)
        {
            return new ExportResult(string.Empty, ExportFormat.Pdf, false, ex.Message);
        }
    }
}