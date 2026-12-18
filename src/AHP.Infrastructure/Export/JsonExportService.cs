namespace AHP.Infrastructure.Export;

using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Infrastructure.Persistence;

/// <summary>
/// JSON export service for exporting models to JSON format.
/// </summary>
public sealed class JsonExportService : IExportService
{
    private readonly JsonModelSerializer _serializer;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonExportService"/> class.
    /// </summary>
    public JsonExportService()
    {
        _serializer = new JsonModelSerializer();
    }

    /// <inheritdoc/>
    public async Task<ExportResult> ExportAsync(IModel model, ExportOptions options)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(options);

        try
        {
            var json = _serializer.Serialize(model);
            
            var outputPath = options.OutputPath ?? Path.Combine(Path.GetTempPath(), $"{model.Name}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.json");
            
            // Ensure directory exists
            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(outputPath, json);

            return new ExportResult(outputPath, ExportFormat.Json, true);
        }
        catch (Exception ex)
        {
            return new ExportResult(string.Empty, ExportFormat.Json, false, ex.Message);
        }
    }
}