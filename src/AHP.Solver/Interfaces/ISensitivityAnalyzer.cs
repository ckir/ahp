namespace AHP.Solver.Interfaces;

using global::AHP.Core.Models;

/// <summary>
/// Interface for performing sensitivity analysis on AHP models.
/// </summary>
public interface ISensitivityAnalyzer
{
    /// <summary>
    /// Performs sensitivity analysis on a hierarchical model.
    /// </summary>
    /// <param name="model">The model to analyze.</param>
    /// <param name="targetElementId">The element to perturb.</param>
    /// <param name="perturbationRange">The range of perturbation (default: 0.1 = ±10%).</param>
    /// <returns>The sensitivity analysis results.</returns>
    SensitivityResult Analyze(HierarchicalModel model, ElementId targetElementId, double perturbationRange = 0.1);
}

/// <summary>
/// Represents the results of a sensitivity analysis.
/// </summary>
/// <param name="TargetElementId">The element that was perturbed.</param>
/// <param name="Results">The sensitivity results for each comparison.</param>
public sealed record SensitivityResult(
    ElementId TargetElementId,
    IReadOnlyList<SensitivityComparisonResult> Results);

/// <summary>
/// Represents the sensitivity result for a single comparison.
/// </summary>
/// <param name="ComparisonIndex">The index of the comparison in the matrix.</param>
/// <param name="OriginalWeight">The original weight of the target element.</param>
/// <param name="PerturbedWeight">The weight after perturbation.</param>
/// <param name="WeightChange">The absolute change in weight.</param>
/// <param name="RankChange">The change in rank (positive = improved rank).</param>
public sealed record SensitivityComparisonResult(
    int ComparisonIndex,
    double OriginalWeight,
    double PerturbedWeight,
    double WeightChange,
    int RankChange);
