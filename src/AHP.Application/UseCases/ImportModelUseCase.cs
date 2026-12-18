namespace AHP.Application.UseCases;

using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// Use case for importing a model from various formats.
/// </summary>
public sealed class ImportModelUseCase
{
    private readonly IImportService _importService;
    private readonly IModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportModelUseCase"/> class.
    /// </summary>
    /// <param name="importService">The import service.</param>
    /// <param name="repository">The model repository.</param>
    public ImportModelUseCase(IImportService importService, IModelRepository repository)
    {
        _importService = importService ?? throw new ArgumentNullException(nameof(importService));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Imports a model from a file.
    /// </summary>
    /// <param name="filePath">The path to the file to import.</param>
    /// <returns>The imported model.</returns>
    public async Task<IModel> ImportFromFileAsync(string filePath)
    {
        var model = await _importService.ImportAsync(filePath);
        await _repository.SaveAsync(model);
        return model;
    }

    /// <summary>
    /// Imports a model from a JSON string.
    /// </summary>
    /// <param name="json">The JSON string containing the model.</param>
    /// <returns>The imported model.</returns>
    public async Task<IModel> ImportFromJsonAsync(string json)
    {
        var model = await _importService.ImportFromJsonAsync(json);
        await _repository.SaveAsync(model);
        return model;
    }
}
