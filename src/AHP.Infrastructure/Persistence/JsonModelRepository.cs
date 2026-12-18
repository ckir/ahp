namespace AHP.Infrastructure.Persistence;

using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;

/// <summary>
/// JSON file-based model repository implementation.
/// </summary>
public sealed class JsonModelRepository : IModelRepository, IImportService
{
    private readonly JsonModelSerializer _serializer;
    private readonly string _storagePath;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonModelRepository"/> class.
    /// </summary>
    /// <param name="serializer">The JSON serializer.</param>
    /// <param name="storagePath">The directory path for storing model files.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="serializer"/> or <paramref name="storagePath"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="storagePath"/> is empty or whitespace.</exception>
    public JsonModelRepository(JsonModelSerializer serializer, string storagePath)
    {
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        _storagePath = storagePath ?? throw new ArgumentNullException(nameof(storagePath));

        if (string.IsNullOrWhiteSpace(_storagePath))
        {
            throw new ArgumentException("Storage path cannot be empty.", nameof(storagePath));
        }

        Directory.CreateDirectory(_storagePath);
    }

    /// <inheritdoc/>
    public async Task SaveAsync(IModel model)
    {
        ArgumentNullException.ThrowIfNull(model);

        var json = _serializer.Serialize(model);
        var fileName = $"{model.Id.Value:N}.json";
        var filePath = Path.Combine(_storagePath, fileName);

        await File.WriteAllTextAsync(filePath, json);
    }

    /// <inheritdoc/>
    public async Task<IModel?> GetById(ModelId modelId)
    {
        var fileName = $"{modelId.Value:N}.json";
        var filePath = Path.Combine(_storagePath, fileName);

        if (!File.Exists(filePath))
        {
            return null;
        }

        var json = await File.ReadAllTextAsync(filePath);
        return _serializer.Deserialize(json);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IModel>> GetAllAsync()
    {
        var files = Directory.GetFiles(_storagePath, "*.json");
        var models = new List<IModel>();

        foreach (var file in files)
        {
            try
            {
                var json = await File.ReadAllTextAsync(file);
                var model = _serializer.Deserialize(json);
                models.Add(model);
            }
            catch
            {
                // Skip corrupted files
            }
        }

        return models.AsReadOnly();
    }

    /// <inheritdoc/>
    public async Task<bool> DeleteAsync(ModelId modelId)
    {
        var fileName = $"{modelId.Value:N}.json";
        var filePath = Path.Combine(_storagePath, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            return true;
        }

        return false;
    }

    /// <inheritdoc/>
    public async Task<IModel> ImportAsync(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath);
        return _serializer.Deserialize(json);
    }

    /// <inheritdoc/>
    public async Task<IModel> ImportFromJsonAsync(string json)
    {
        return _serializer.Deserialize(json);
    }
}
