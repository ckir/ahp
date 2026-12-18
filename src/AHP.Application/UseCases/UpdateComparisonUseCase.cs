namespace AHP.Application.UseCases;

using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Core.ValueObjects;

/// <summary>
/// Use case for updating pairwise comparisons in a model.
/// </summary>
public sealed class UpdateComparisonUseCase
{
    private readonly IModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateComparisonUseCase"/> class.
    /// </summary>
    /// <param name="repository">The model repository.</param>
    public UpdateComparisonUseCase(IModelRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// Updates a single pairwise comparison in a matrix.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="parentElementId">The parent element identifier (matrix owner).</param>
    /// <param name="rowIndex">The row index.</param>
    /// <param name="columnIndex">The column index.</param>
    /// <param name="value">The new comparison value.</param>
    /// <returns>The updated model.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the model or matrix is not found.</exception>
    /// <exception cref="ArgumentException">Thrown when the comparison value is invalid.</exception>
    public async Task<IModel> UpdateComparisonAsync(
        ModelId modelId,
        ElementId parentElementId,
        int rowIndex,
        int columnIndex,
        ComparisonValue value)
    {
        var model = await _repository.GetById(modelId);
        if (model == null)
        {
            throw new InvalidOperationException($"Model with ID {modelId} not found.");
        }

        var matrix = GetMatrix(model, parentElementId);
        if (matrix == null)
        {
            throw new InvalidOperationException($"Comparison matrix for element {parentElementId} not found.");
        }

        // Create new matrix with updated comparison
        var comparisons = matrix.Comparisons.ToList();
        var existingIndex = comparisons.FindIndex(c => c.RowIndex == rowIndex && c.ColumnIndex == columnIndex);
        
        if (existingIndex >= 0)
        {
            comparisons[existingIndex] = new Comparison(rowIndex, columnIndex, value);
        }
        else
        {
            comparisons.Add(new Comparison(rowIndex, columnIndex, value));
        }

        var newMatrix = PairwiseComparisonMatrix.Create(matrix.Size, comparisons);
        SetMatrix(model, parentElementId, newMatrix);

        await _repository.SaveAsync(model);
        return model;
    }

    /// <summary>
    /// Updates multiple pairwise comparisons in a matrix.
    /// </summary>
    /// <param name="modelId">The model identifier.</param>
    /// <param name="parentElementId">The parent element identifier (matrix owner).</param>
    /// <param name="comparisons">The new comparisons.</param>
    /// <returns>The updated model.</returns>
    public async Task<IModel> UpdateComparisonsAsync(
        ModelId modelId,
        ElementId parentElementId,
        IEnumerable<Comparison> comparisons)
    {
        var model = await _repository.GetById(modelId);
        if (model == null)
        {
            throw new InvalidOperationException($"Model with ID {modelId} not found.");
        }

        var matrix = GetMatrix(model, parentElementId);
        if (matrix == null)
        {
            throw new InvalidOperationException($"Comparison matrix for element {parentElementId} not found.");
        }

        var newMatrix = PairwiseComparisonMatrix.Create(matrix.Size, comparisons);
        SetMatrix(model, parentElementId, newMatrix);

        await _repository.SaveAsync(model);
        return model;
    }

    private static PairwiseComparisonMatrix? GetMatrix(IModel model, ElementId parentElementId)
    {
        return model switch
        {
            HierarchicalModel hm => hm.GetComparisonMatrix(parentElementId),
            NetworkModel nm => nm.GetComparisonMatrix(parentElementId),
            _ => null
        };
    }

    private static void SetMatrix(IModel model, ElementId parentElementId, PairwiseComparisonMatrix matrix)
    {
        switch (model)
        {
            case HierarchicalModel hm:
                hm.SetComparisonMatrix(parentElementId, matrix);
                break;
            case NetworkModel nm:
                nm.SetComparisonMatrix(parentElementId, matrix);
                break;
        }
    }
}