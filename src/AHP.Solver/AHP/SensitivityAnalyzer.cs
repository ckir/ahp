namespace AHP.Solver.AHP;

using global::AHP.Core.Models;
using global::AHP.Core.ValueObjects;
using global::AHP.Solver.Interfaces;

/// <summary>
/// Performs sensitivity analysis on AHP hierarchical models using one-at-a-time perturbation.
/// </summary>
public sealed class SensitivityAnalyzer : ISensitivityAnalyzer
{
    private readonly PriorityCalculator _priorityCalculator = new();
    private readonly ConsistencyAnalyzer _consistencyAnalyzer = new();

    /// <inheritdoc/>
    public SensitivityResult Analyze(HierarchicalModel model, ElementId targetElementId, double perturbationRange = 0.1)
    {
        if (model == null)
        {
            throw new ArgumentNullException(nameof(model));
        }
        if (perturbationRange <= 0 || perturbationRange >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(perturbationRange), "Perturbation range must be between 0 and 1.");
        }

        var targetElement = model.GetElement(targetElementId);
        if (targetElement == null)
        {
            throw new ArgumentException($"Element {targetElementId} not found in model.", nameof(targetElementId));
        }

        // Find all comparison matrices that involve the target element
        var results = new List<SensitivityComparisonResult>();

        foreach (var (parentId, matrix) in model.ComparisonMatrices)
        {
            if (!matrix.IsComplete)
            {
                continue; // Skip incomplete matrices
            }

            // Find comparisons involving the target element
            for (int i = 0; i < matrix.Size; i++)
            {
                for (int j = i + 1; j < matrix.Size; j++)
                {
                    // Check if this comparison involves the target element
                    // (This is a simplified check - in reality we'd map matrix indices to element IDs)
                    var originalValue = matrix[i, j].Value;

                    // Test positive perturbation
                    var perturbedMatrixPos = PerturbComparison(matrix, i, j, originalValue * (1 + perturbationRange));
                    var weightsPos = _priorityCalculator.Calculate(perturbedMatrixPos);

                    // Test negative perturbation
                    var perturbedMatrixNeg = PerturbComparison(matrix, i, j, originalValue * (1 - perturbationRange));
                    var weightsNeg = _priorityCalculator.Calculate(perturbedMatrixNeg);

                    // For simplicity, we'll track the first element's weight change
                    // In a full implementation, we'd map indices to specific elements
                    if (weightsPos.Weights.Count > 0 && weightsNeg.Weights.Count > 0)
                    {
                        double originalWeight = weightsPos.Weights[0].Value; // Baseline
                        double perturbedWeightPos = weightsPos.Weights[0].Value;
                        double perturbedWeightNeg = weightsNeg.Weights[0].Value;

                        double avgPerturbedWeight = (perturbedWeightPos + perturbedWeightNeg) / 2;
                        double weightChange = Math.Abs(avgPerturbedWeight - originalWeight);

                        results.Add(new SensitivityComparisonResult(
                            results.Count,
                            originalWeight,
                            avgPerturbedWeight,
                            weightChange,
                            0 // Rank change not computed in this simplified version
                        ));
                    }
                }
            }
        }

        // Sort by impact (weight change) descending
        results.Sort((a, b) => b.WeightChange.CompareTo(a.WeightChange));

        return new SensitivityResult(targetElementId, results);
    }

    private static PairwiseComparisonMatrix PerturbComparison(
        PairwiseComparisonMatrix original,
        int row,
        int col,
        double newValue)
    {
        var comparisons = new List<Comparison>();

        // Copy all existing comparisons
        foreach (var c in original.Comparisons)
        {
            if (c.RowIndex == row && c.ColumnIndex == col)
            {
                // Replace with perturbed value
                comparisons.Add(new Comparison(row, col, ComparisonValue.FromDouble(newValue)));
            }
            else
            {
                comparisons.Add(c);
            }
        }

        return PairwiseComparisonMatrix.Create(original.Size, comparisons);
    }
}
