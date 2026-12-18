namespace AHP.Infrastructure.Persistence;

using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Core.ValueObjects;
using System.Text.Json;

/// <summary>
/// JSON serializer for AHP/ANP models.
/// </summary>
public sealed class JsonModelSerializer
{
    private readonly JsonSerializerOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonModelSerializer"/> class.
    /// </summary>
    public JsonModelSerializer()
    {
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Converters =
            {
                new ModelIdJsonConverter(),
                new ElementIdJsonConverter(),
                new ComparisonValueJsonConverter(),
                new WeightJsonConverter(),
                new ConsistencyRatioJsonConverter(),
                new PriorityVectorJsonConverter(),
                new ModelJsonConverter(),
                new ElementJsonConverter(),
                new HierarchicalModelJsonConverter(),
                new NetworkModelJsonConverter(),
                new ClusterJsonConverter(),
                new NodeJsonConverter(),
                new AlternativeJsonConverter(),
                new PairwiseComparisonMatrixJsonConverter(),
                new ComparisonJsonConverter()
            }
        };
    }

    /// <summary>
    /// Serializes a model to JSON.
    /// </summary>
    /// <param name="model">The model to serialize.</param>
    /// <returns>The JSON string representation of the model.</returns>
    public string Serialize(IModel model)
    {
        return JsonSerializer.Serialize(model, _options);
    }

    /// <summary>
    /// Deserializes a model from JSON.
    /// </summary>
    /// <param name="json">The JSON string to deserialize.</param>
    /// <returns>The deserialized model.</returns>
    public IModel Deserialize(string json)
    {
        return JsonSerializer.Deserialize<IModel>(json, _options)!
            ?? throw new InvalidOperationException("Failed to deserialize model.");
    }
}
