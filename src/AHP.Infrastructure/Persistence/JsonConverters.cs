namespace AHP.Infrastructure.Persistence;

using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Core.ValueObjects;
using System.Text.Json;
using System.Text.Json.Serialization;

#region Value Object Converters

/// <summary>
/// JSON converter for <see cref="ModelId"/>.
/// </summary>
public sealed class ModelIdJsonConverter : JsonConverter<ModelId>
{
    /// <inheritdoc/>
    public override ModelId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var guid = reader.GetGuid();
        return new ModelId(guid);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ModelId value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value.ToString());
    }
}

/// <summary>
/// JSON converter for <see cref="ElementId"/>.
/// </summary>
public sealed class ElementIdJsonConverter : JsonConverter<ElementId>
{
    /// <inheritdoc/>
    public override ElementId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var guid = reader.GetGuid();
        return new ElementId(guid);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ElementId value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value.ToString());
    }
}

/// <summary>
/// JSON converter for <see cref="ComparisonValue"/>.
/// </summary>
public sealed class ComparisonValueJsonConverter : JsonConverter<ComparisonValue>
{
    /// <inheritdoc/>
    public override ComparisonValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetDouble();
        return ComparisonValue.FromDouble(value);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ComparisonValue value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Value);
    }
}

/// <summary>
/// JSON converter for <see cref="Weight"/>.
/// </summary>
public sealed class WeightJsonConverter : JsonConverter<Weight>
{
    /// <inheritdoc/>
    public override Weight Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetDouble();
        return Weight.FromDouble(value);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Weight value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Value);
    }
}

/// <summary>
/// JSON converter for <see cref="ConsistencyRatio"/>.
/// </summary>
public sealed class ConsistencyRatioJsonConverter : JsonConverter<ConsistencyRatio>
{
    /// <inheritdoc/>
    public override ConsistencyRatio Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetDouble();
        return new ConsistencyRatio(value);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, ConsistencyRatio value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Value);
    }
}

/// <summary>
/// JSON converter for <see cref="PriorityVector"/>.
/// </summary>
public sealed class PriorityVectorJsonConverter : JsonConverter<PriorityVector>
{
    /// <inheritdoc/>
    public override PriorityVector Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var weights = new List<Weight>();
        var cr = new ConsistencyRatio(0);
        bool converged = true;

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException("Expected start of object for PriorityVector.");
        }

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                break;
            }

            if (reader.TokenType == JsonTokenType.PropertyName)
            {
                var propertyName = reader.GetString();
                reader.Read();

                switch (propertyName)
                {
                    case "weights":
                        weights.AddRange(JsonSerializer.Deserialize<Weight[]>(ref reader, options) ?? []);
                        break;
                    case "consistencyRatio":
                        cr = JsonSerializer.Deserialize<ConsistencyRatio>(ref reader, options)!;
                        break;
                    case "converged":
                        converged = reader.GetBoolean();
                        break;
                }
            }
        }

        return new PriorityVector(weights.ToArray(), cr, converged);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, PriorityVector value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("weights");
        JsonSerializer.Serialize(writer, value.Weights, options);
        writer.WritePropertyName("consistencyRatio");
        JsonSerializer.Serialize(writer, value.ConsistencyRatio, options);
        writer.WritePropertyName("converged");
        writer.WriteBooleanValue(value.Converged);
        writer.WriteEndObject();
    }
}

#endregion

#region Model Converters

/// <summary>
/// JSON converter for <see cref="HierarchicalModel"/>.
/// </summary>
public sealed class HierarchicalModelJsonConverter : JsonConverter<HierarchicalModel>
{
    /// <inheritdoc/>
    public override HierarchicalModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var id = root.GetProperty("id").Deserialize<ModelId>(options)!;
        var name = root.GetProperty("name").GetString()!;
        var goal = root.GetProperty("goal").GetString()!;
        var description = root.TryGetProperty("description", out var desc) ? desc.GetString() : null;
        var createdAt = root.GetProperty("createdAt").GetDateTime();
        var modifiedAt = root.GetProperty("modifiedAt").GetDateTime();

        var model = new HierarchicalModel(id, name, goal, description);
        
        // Set CreatedAt and ModifiedAt via reflection since they're init-only
        typeof(Model).GetProperty("CreatedAt")!.SetValue(model, createdAt);
        typeof(Model).GetProperty("ModifiedAt")!.SetValue(model, modifiedAt);

        // Deserialize elements
        if (root.TryGetProperty("elements", out var elementsProp))
        {
            foreach (var elementJson in elementsProp.EnumerateArray())
            {
                var element = JsonSerializer.Deserialize<IElement>(elementJson.GetRawText(), options)!;
                model.AddElement(element);
            }
        }

        // Deserialize criteria cluster
        if (root.TryGetProperty("criteriaClusterId", out var criteriaClusterIdProp) && criteriaClusterIdProp.ValueKind != JsonValueKind.Null)
        {
            var criteriaClusterId = criteriaClusterIdProp.Deserialize<ElementId>(options)!;
            var criteriaIds = root.GetProperty("criteriaIds").Deserialize<ElementId[]>(options)!;
            model.SetCriteriaCluster(criteriaClusterId, criteriaIds);
        }

        // Deserialize alternatives cluster
        if (root.TryGetProperty("alternativesClusterId", out var altClusterIdProp) && altClusterIdProp.ValueKind != JsonValueKind.Null)
        {
            var altClusterId = altClusterIdProp.Deserialize<ElementId>(options)!;
            var altIds = root.GetProperty("alternativeIds").Deserialize<ElementId[]>(options)!;
            model.SetAlternativesCluster(altClusterId, altIds);
        }

        // Deserialize comparison matrices
        if (root.TryGetProperty("comparisonMatrices", out var matricesProp))
        {
            foreach (var matrixProp in matricesProp.EnumerateObject())
            {
                var parentId = ElementId.Parse(matrixProp.Name);
                var matrix = matrixProp.Value.Deserialize<PairwiseComparisonMatrix>(options)!;
                model.SetComparisonMatrix(parentId, matrix);
            }
        }

        return model;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, HierarchicalModel value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("modelType");
        writer.WriteStringValue("Hierarchical");
        writer.WritePropertyName("id");
        JsonSerializer.Serialize(writer, value.Id, options);
        writer.WritePropertyName("name");
        writer.WriteStringValue(value.Name);
        writer.WritePropertyName("goal");
        writer.WriteStringValue(value.Goal);
        writer.WritePropertyName("description");
        JsonSerializer.Serialize(writer, value.Description, options);
        writer.WritePropertyName("createdAt");
        writer.WriteStringValue(value.CreatedAt.ToString("o"));
        writer.WritePropertyName("modifiedAt");
        writer.WriteStringValue(value.ModifiedAt.ToString("o"));

        // Elements
        writer.WritePropertyName("elements");
        writer.WriteStartArray();
        foreach (var element in value.GetAllElements())
        {
            JsonSerializer.Serialize(writer, element, options);
        }
        writer.WriteEndArray();

        // Criteria cluster
        writer.WritePropertyName("criteriaClusterId");
        JsonSerializer.Serialize(writer, value.CriteriaClusterId, options);
        writer.WritePropertyName("criteriaIds");
        JsonSerializer.Serialize(writer, value.CriteriaIds, options);

        // Alternatives cluster
        writer.WritePropertyName("alternativesClusterId");
        JsonSerializer.Serialize(writer, value.AlternativesClusterId, options);
        writer.WritePropertyName("alternativeIds");
        JsonSerializer.Serialize(writer, value.AlternativeIds, options);

        // Comparison matrices
        writer.WritePropertyName("comparisonMatrices");
        writer.WriteStartObject();
        foreach (var kvp in value.ComparisonMatrices)
        {
            writer.WritePropertyName(kvp.Key.Value.ToString());
            JsonSerializer.Serialize(writer, kvp.Value, options);
        }
        writer.WriteEndObject();

        writer.WriteEndObject();
    }
}

/// <summary>
/// JSON converter for <see cref="NetworkModel"/>.
/// </summary>
public sealed class NetworkModelJsonConverter : JsonConverter<NetworkModel>
{
    /// <inheritdoc/>
    public override NetworkModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var id = root.GetProperty("id").Deserialize<ModelId>(options)!;
        var name = root.GetProperty("name").GetString()!;
        var goal = root.GetProperty("goal").GetString()!;
        var description = root.TryGetProperty("description", out var desc) ? desc.GetString() : null;
        var createdAt = root.GetProperty("createdAt").GetDateTime();
        var modifiedAt = root.GetProperty("modifiedAt").GetDateTime();

        var model = new NetworkModel(id, name, goal, description);
        
        typeof(Model).GetProperty("CreatedAt")!.SetValue(model, createdAt);
        typeof(Model).GetProperty("ModifiedAt")!.SetValue(model, modifiedAt);

        // Deserialize elements
        if (root.TryGetProperty("elements", out var elementsProp))
        {
            foreach (var elementJson in elementsProp.EnumerateArray())
            {
                var element = JsonSerializer.Deserialize<IElement>(elementJson.GetRawText(), options)!;
                model.AddElement(element);
            }
        }

        // Deserialize cluster order
        if (root.TryGetProperty("clusterOrder", out var clusterOrderProp))
        {
            var clusterIds = clusterOrderProp.Deserialize<ElementId[]>(options)!;
            foreach (var clusterId in clusterIds)
            {
                model.AddCluster(clusterId);
            }
        }

        // Deserialize inner dependencies
        if (root.TryGetProperty("innerDependencies", out var innerDepProp))
        {
            foreach (var depProp in innerDepProp.EnumerateObject())
            {
                var clusterId = ElementId.Parse(depProp.Name);
                var nodeIds = depProp.Value.Deserialize<ElementId[]>(options)!;
                model.SetInnerDependency(clusterId, nodeIds);
            }
        }

        // Deserialize outer dependencies
        if (root.TryGetProperty("outerDependencies", out var outerDepProp))
        {
            foreach (var depProp in outerDepProp.EnumerateObject())
            {
                var sourceId = ElementId.Parse(depProp.Name);
                var targetIds = depProp.Value.Deserialize<ElementId[]>(options)!;
                model.SetOuterDependency(sourceId, targetIds);
            }
        }

        // Deserialize comparison matrices
        if (root.TryGetProperty("comparisonMatrices", out var matricesProp))
        {
            foreach (var matrixProp in matricesProp.EnumerateObject())
            {
                var clusterId = ElementId.Parse(matrixProp.Name);
                var matrix = matrixProp.Value.Deserialize<PairwiseComparisonMatrix>(options)!;
                model.SetComparisonMatrix(clusterId, matrix);
            }
        }

        return model;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, NetworkModel value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("modelType");
        writer.WriteStringValue("Network");
        writer.WritePropertyName("id");
        JsonSerializer.Serialize(writer, value.Id, options);
        writer.WritePropertyName("name");
        writer.WriteStringValue(value.Name);
        writer.WritePropertyName("goal");
        writer.WriteStringValue(value.Goal);
        writer.WritePropertyName("description");
        JsonSerializer.Serialize(writer, value.Description, options);
        writer.WritePropertyName("createdAt");
        writer.WriteStringValue(value.CreatedAt.ToString("o"));
        writer.WritePropertyName("modifiedAt");
        writer.WriteStringValue(value.ModifiedAt.ToString("o"));

        // Elements
        writer.WritePropertyName("elements");
        writer.WriteStartArray();
        foreach (var element in value.GetAllElements())
        {
            JsonSerializer.Serialize(writer, element, options);
        }
        writer.WriteEndArray();

        // Cluster order
        writer.WritePropertyName("clusterOrder");
        JsonSerializer.Serialize(writer, value.ClusterOrder, options);

        // Inner dependencies
        writer.WritePropertyName("innerDependencies");
        writer.WriteStartObject();
        foreach (var kvp in value.InnerDependencies)
        {
            writer.WritePropertyName(kvp.Key.Value.ToString());
            JsonSerializer.Serialize(writer, kvp.Value, options);
        }
        writer.WriteEndObject();

        // Outer dependencies
        writer.WritePropertyName("outerDependencies");
        writer.WriteStartObject();
        foreach (var kvp in value.OuterDependencies)
        {
            writer.WritePropertyName(kvp.Key.Value.ToString());
            JsonSerializer.Serialize(writer, kvp.Value, options);
        }
        writer.WriteEndObject();

        // Comparison matrices
        writer.WritePropertyName("comparisonMatrices");
        writer.WriteStartObject();
        foreach (var kvp in value.ComparisonMatrices)
        {
            writer.WritePropertyName(kvp.Key.Value.ToString());
            JsonSerializer.Serialize(writer, kvp.Value, options);
        }
        writer.WriteEndObject();

        writer.WriteEndObject();
    }
}

/// <summary>
/// JSON converter for <see cref="IModel"/>.
/// </summary>
public sealed class ModelJsonConverter : JsonConverter<IModel>
{
    /// <inheritdoc/>
    public override IModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var modelType = root.GetProperty("modelType").GetString();

        return modelType switch
        {
            "Hierarchical" => JsonSerializer.Deserialize<HierarchicalModel>(root.GetRawText(), options)!,
            "Network" => JsonSerializer.Deserialize<NetworkModel>(root.GetRawText(), options)!,
            _ => throw new JsonException($"Unknown model type: {modelType}")
        };
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, IModel value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case HierarchicalModel hm:
                JsonSerializer.Serialize(writer, hm, options);
                break;
            case NetworkModel nm:
                JsonSerializer.Serialize(writer, nm, options);
                break;
            default:
                throw new JsonException($"Unknown model type: {value.GetType().Name}");
        }
    }
}

#endregion

#region Element Converters

/// <summary>
/// JSON converter for <see cref="IElement"/>.
/// </summary>
public sealed class ElementJsonConverter : JsonConverter<IElement>
{
    /// <inheritdoc/>
    public override IElement Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var elementType = root.GetProperty("elementType").GetString();

        return elementType switch
        {
            "Cluster" => JsonSerializer.Deserialize<Cluster>(root.GetRawText(), options)!,
            "Node" => JsonSerializer.Deserialize<Node>(root.GetRawText(), options)!,
            "Alternative" => JsonSerializer.Deserialize<Alternative>(root.GetRawText(), options)!,
            _ => throw new JsonException($"Unknown element type: {elementType}")
        };
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, IElement value, JsonSerializerOptions options)
    {
        switch (value)
        {
            case Cluster c:
                JsonSerializer.Serialize(writer, c, options);
                break;
            case Node n:
                JsonSerializer.Serialize(writer, n, options);
                break;
            case Alternative a:
                JsonSerializer.Serialize(writer, a, options);
                break;
            default:
                throw new JsonException($"Unknown element type: {value.GetType().Name}");
        }
    }
}

/// <summary>
/// JSON converter for <see cref="Cluster"/>.
/// </summary>
public sealed class ClusterJsonConverter : JsonConverter<Cluster>
{
    /// <inheritdoc/>
    public override Cluster Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var id = root.GetProperty("id").Deserialize<ElementId>(options)!;
        var name = root.GetProperty("name").GetString()!;
        var description = root.TryGetProperty("description", out var desc) ? desc.GetString() : null;

        var cluster = new Cluster(id, name, description);

        if (root.TryGetProperty("nodeIds", out var nodeIdsProp))
        {
            var nodeIds = nodeIdsProp.Deserialize<ElementId[]>(options)!;
            foreach (var nodeId in nodeIds)
            {
                cluster.AddNode(nodeId);
            }
        }

        return cluster;
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Cluster value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("elementType");
        writer.WriteStringValue("Cluster");
        writer.WritePropertyName("id");
        JsonSerializer.Serialize(writer, value.Id, options);
        writer.WritePropertyName("name");
        writer.WriteStringValue(value.Name);
        writer.WritePropertyName("description");
        JsonSerializer.Serialize(writer, value.Description, options);
        writer.WritePropertyName("nodeIds");
        JsonSerializer.Serialize(writer, value.NodeIds, options);
        writer.WriteEndObject();
    }
}

/// <summary>
/// JSON converter for <see cref="Node"/>.
/// </summary>
public sealed class NodeJsonConverter : JsonConverter<Node>
{
    /// <inheritdoc/>
    public override Node Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var id = root.GetProperty("id").Deserialize<ElementId>(options)!;
        var name = root.GetProperty("name").GetString()!;
        var description = root.TryGetProperty("description", out var desc) ? desc.GetString() : null;
        var clusterId = root.GetProperty("clusterId").Deserialize<ElementId>(options)!;

        return new Node(id, name, description, clusterId);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Node value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("elementType");
        writer.WriteStringValue("Node");
        writer.WritePropertyName("id");
        JsonSerializer.Serialize(writer, value.Id, options);
        writer.WritePropertyName("name");
        writer.WriteStringValue(value.Name);
        writer.WritePropertyName("description");
        JsonSerializer.Serialize(writer, value.Description, options);
        writer.WritePropertyName("clusterId");
        JsonSerializer.Serialize(writer, value.ClusterId, options);
        writer.WriteEndObject();
    }
}

/// <summary>
/// JSON converter for <see cref="Alternative"/>.
/// </summary>
public sealed class AlternativeJsonConverter : JsonConverter<Alternative>
{
    /// <inheritdoc/>
    public override Alternative Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var id = root.GetProperty("id").Deserialize<ElementId>(options)!;
        var name = root.GetProperty("name").GetString()!;
        var description = root.TryGetProperty("description", out var desc) ? desc.GetString() : null;
        var clusterId = root.GetProperty("clusterId").Deserialize<ElementId>(options)!;

        return new Alternative(id, name, description, clusterId);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Alternative value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("elementType");
        writer.WriteStringValue("Alternative");
        writer.WritePropertyName("id");
        JsonSerializer.Serialize(writer, value.Id, options);
        writer.WritePropertyName("name");
        writer.WriteStringValue(value.Name);
        writer.WritePropertyName("description");
        JsonSerializer.Serialize(writer, value.Description, options);
        writer.WritePropertyName("clusterId");
        JsonSerializer.Serialize(writer, value.ClusterId, options);
        writer.WriteEndObject();
    }
}

#endregion

#region Comparison Converters

/// <summary>
/// JSON converter for <see cref="PairwiseComparisonMatrix"/>.
/// </summary>
public sealed class PairwiseComparisonMatrixJsonConverter : JsonConverter<PairwiseComparisonMatrix>
{
    /// <inheritdoc/>
    public override PairwiseComparisonMatrix Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var size = root.GetProperty("size").GetInt32();
        var comparisons = root.GetProperty("comparisons").Deserialize<Comparison[]>(options)!;

        return PairwiseComparisonMatrix.Create(size, comparisons);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, PairwiseComparisonMatrix value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("size");
        writer.WriteNumberValue(value.Size);
        writer.WritePropertyName("comparisons");
        JsonSerializer.Serialize(writer, value.Comparisons, options);
        writer.WriteEndObject();
    }
}

/// <summary>
/// JSON converter for <see cref="Comparison"/>.
/// </summary>
public sealed class ComparisonJsonConverter : JsonConverter<Comparison>
{
    /// <inheritdoc/>
    public override Comparison Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        var rowIndex = root.GetProperty("rowIndex").GetInt32();
        var columnIndex = root.GetProperty("columnIndex").GetInt32();
        var value = root.GetProperty("value").Deserialize<ComparisonValue>(options)!;

        return new Comparison(rowIndex, columnIndex, value);
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Comparison value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WritePropertyName("rowIndex");
        writer.WriteNumberValue(value.RowIndex);
        writer.WritePropertyName("columnIndex");
        writer.WriteNumberValue(value.ColumnIndex);
        writer.WritePropertyName("value");
        JsonSerializer.Serialize(writer, value.Value, options);
        writer.WriteEndObject();
    }
}

#endregion