namespace AHP.Application.UseCases;

using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Use case for exporting a model to various formats.
/// </summary>
public sealed class ExportModelUseCase : IExportModelUseCase
{
    private readonly IExportService _exportService;
    private readonly IModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportModelUseCase"/> class.
    /// </summary>
    /// <param name="exportService">The export service.</param>
    /// <param name="repository">The model repository.</param>
    public ExportModelUseCase(IExportService exportService, IModelRepository repository)
    {
        _exportService = exportService ?? throw new ArgumentNullException(nameof(exportService));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Exports a model to the specified format.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="options">The export options.</param>
    /// <returns>The export result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the model is not found.</exception>
    public async Task<ExportResult> Execute(ModelId modelId, ExportOptions options)
    {
        var model = await _repository.GetById(modelId);
        if (model == null)
        {
            throw new InvalidOperationException($"Model with ID {modelId} not found.");
        }

        return await _exportService.ExportAsync(model, options);
    }
}
