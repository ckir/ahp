using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AHP.Application.DTOs;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using System.Collections.ObjectModel;

namespace AHP.Presentation.ViewModels;

/// <summary>
/// View model for displaying priority calculation results.
/// </summary>
public sealed partial class ResultsViewModel : ObservableObject
{
    [ObservableProperty]
    private PriorityCalculationResult? _results;

    [ObservableProperty]
    private IModel? _model;

    [ObservableProperty]
    private ObservableCollection<CriteriaWeightRow> _criteriaWeights = new();

    [ObservableProperty]
    private ObservableCollection<AlternativeWeightRow> _alternativeWeights = new();

    [ObservableProperty]
    private ObservableCollection<ConsistencyRow> _consistencyRatios = new();

    [ObservableProperty]
    private string _convergenceStatus = string.Empty;

    [ObservableProperty]
    private bool _hasResults;

    /// <summary>
    /// Initializes a new instance of the <see cref="ResultsViewModel"/> class.
    /// </summary>
    public ResultsViewModel()
    {
    }

    /// <summary>
    /// Updates the view model with new results.
    /// </summary>
    /// <param name="results">The calculation results.</param>
    /// <param name="model">The model that was calculated.</param>
    public void UpdateResults(PriorityCalculationResult results, IModel model)
    {
        Results = results;
        Model = model;
        HasResults = results != null;

        if (results != null)
        {
            UpdateCriteriaWeights(results.CriteriaWeights);
            UpdateAlternativeWeights(results.AlternativeWeights);
            UpdateConsistencyRatios(results.ConsistencyRatios);
            ConvergenceStatus = results.Converged ? "Converged" : "Did Not Converge";
        }
        else
        {
            CriteriaWeights.Clear();
            AlternativeWeights.Clear();
            ConsistencyRatios.Clear();
            ConvergenceStatus = string.Empty;
        }
    }

    private void UpdateCriteriaWeights(IReadOnlyList<PriorityVectorDto> weights)
    {
        CriteriaWeights.Clear();
        for (int i = 0; i < weights.Count; i++)
        {
            var w = weights[i];
            var element = Model?.GetElement(w.ElementId);
            CriteriaWeights.Add(new CriteriaWeightRow
            {
                Rank = w.Rank,
                Name = w.ElementName,
                Description = element?.Description ?? string.Empty,
                Weight = w.Weight,
                Percentage = w.Weight * 100
            });
        }
    }

    private void UpdateAlternativeWeights(IReadOnlyList<PriorityVectorDto> weights)
    {
        AlternativeWeights.Clear();
        for (int i = 0; i < weights.Count; i++)
        {
            var w = weights[i];
            var element = Model?.GetElement(w.ElementId);
            AlternativeWeights.Add(new AlternativeWeightRow
            {
                Rank = w.Rank,
                Name = w.ElementName,
                Description = element?.Description ?? string.Empty,
                Weight = w.Weight,
                Percentage = w.Weight * 100
            });
        }
    }

    private void UpdateConsistencyRatios(IReadOnlyList<ConsistencyRatioDto> ratios)
    {
        ConsistencyRatios.Clear();
        foreach (var ratio in ratios)
        {
            var element = Model?.GetElement(ratio.MatrixId);
            ConsistencyRatios.Add(new ConsistencyRow
            {
                MatrixName = element?.Name ?? ratio.MatrixId.ToString(),
                Value = ratio.Value,
                IsAcceptable = ratio.IsAcceptable,
                StatusText = ratio.IsAcceptable ? "Acceptable" : (ratio.Value > 0.2 ? "High Inconsistency" : "Warning")
            });
        }
    }

    /// <summary>
    /// Row data for criteria weights display.
    /// </summary>
    public sealed class CriteriaWeightRow
    {
        public int Rank { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Row data for alternative weights display.
    /// </summary>
    public sealed class AlternativeWeightRow
    {
        public int Rank { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Weight { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Row data for consistency ratios display.
    /// </summary>
    public sealed class ConsistencyRow
    {
        public string MatrixName { get; set; } = string.Empty;
        public double Value { get; set; }
        public bool IsAcceptable { get; set; }
        public string StatusText { get; set; } = string.Empty;
    }

    /// <summary>
    /// Gets the overall consistency ratio (first matrix's CR).
    /// </summary>
    public double OverallConsistencyRatio => ConsistencyRatios.Count > 0 ? ConsistencyRatios[0].Value : 0;

    /// <summary>
    /// Gets the overall consistency index.
    /// </summary>
    public double OverallConsistencyIndex
    {
        get
        {
            if (ConsistencyRatios.Count == 0) return 0;
            var cr = ConsistencyRatios[0].Value;
            var ri = AHP.Core.Models.ConsistencyRatio.GetRandomIndex(3); // Approximate
            return ri > 0 ? cr * ri : 0;
        }
    }

    /// <summary>
    /// Gets the overall random index.
    /// </summary>
    public double OverallRandomIndex => AHP.Core.Models.ConsistencyRatio.GetRandomIndex(3); // Approximate

    /// <summary>
    /// Gets the overall consistency status text.
    /// </summary>
    public string OverallConsistencyStatus
    {
        get
        {
            if (ConsistencyRatios.Count == 0) return "N/A";
            var cr = ConsistencyRatios[0].Value;
            if (cr <= 0.1) return "Acceptable";
            if (cr > 0.2) return "High Inconsistency";
            return "Warning";
        }
    }
}
