using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AHP.Application.DTOs;
using AHP.Application.Interfaces;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Solver.Interfaces;
using System.Collections.ObjectModel;

namespace AHP.Presentation.ViewModels;

/// <summary>
/// View model for sensitivity analysis.
/// </summary>
public sealed partial class SensitivityViewModel : ObservableObject
{
    private readonly IRunSensitivityAnalysisUseCase _sensitivityAnalysisUseCase;
    private readonly IModelRepository _modelRepository;

    [ObservableProperty]
    private IModel? _model;

    [ObservableProperty]
    private ObservableCollection<ElementOption> _availableElements = new();

    [ObservableProperty]
    private ElementOption? _selectedElement;

    [ObservableProperty]
    private double _perturbationRange = 0.1; // 10%

    [ObservableProperty]
    private ObservableCollection<SensitivityResultRow> _results = new();

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    /// <summary>
    /// Gets whether the analysis can be run (model selected and not currently running).
    /// </summary>
    public bool CanRunAnalysis => Model != null && SelectedElement != null && !IsRunning && Model is HierarchicalModel;

    /// <summary>
    /// Gets whether there are results to display.
    /// </summary>
    public bool HasResults => Results.Count > 0;

    /// <summary>
    /// Initializes a new instance of the <see cref="SensitivityViewModel"/> class.
    /// </summary>
    /// <param name="sensitivityAnalysisUseCase">The sensitivity analysis use case.</param>
    /// <param name="modelRepository">The model repository.</param>
    public SensitivityViewModel(
        IRunSensitivityAnalysisUseCase sensitivityAnalysisUseCase,
        IModelRepository modelRepository)
    {
        _sensitivityAnalysisUseCase = sensitivityAnalysisUseCase ?? throw new ArgumentNullException(nameof(sensitivityAnalysisUseCase));
        _modelRepository = modelRepository ?? throw new ArgumentNullException(nameof(modelRepository));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SensitivityViewModel"/> class (for design-time).
    /// </summary>
    public SensitivityViewModel()
    {
        _sensitivityAnalysisUseCase = null!;
        _modelRepository = null!;
    }

    /// <summary>
    /// Sets the model and loads available elements for analysis.
    /// </summary>
    /// <param name="model">The model to analyze.</param>
    public void SetModel(IModel model)
    {
        Model = model;
        LoadAvailableElements();
    }

    private void LoadAvailableElements()
    {
        AvailableElements.Clear();
        
        if (Model == null)
        {
            return;
        }

        // Add criteria
        if (Model is HierarchicalModel hm)
        {
            foreach (var criteriaId in hm.CriteriaIds)
            {
                var element = hm.GetElement(criteriaId);
                if (element != null)
                {
                    AvailableElements.Add(new ElementOption
                    {
                        Id = element.Id,
                        Name = element.Name,
                        Type = "Criterion"
                    });
                }
            }

            // Add alternatives
            foreach (var altId in hm.AlternativeIds)
            {
                var element = hm.GetElement(altId);
                if (element != null)
                {
                    AvailableElements.Add(new ElementOption
                    {
                        Id = element.Id,
                        Name = element.Name,
                        Type = "Alternative"
                    });
                }
            }
        }
        else if (Model is NetworkModel nm)
        {
            // For ANP, add all nodes from clusters
            foreach (var clusterId in nm.ClusterOrder)
            {
                var cluster = nm.GetElement(clusterId) as Cluster;
                if (cluster != null)
                {
                    foreach (var nodeId in cluster.NodeIds)
                    {
                        var element = nm.GetElement(nodeId);
                        if (element != null)
                        {
                            AvailableElements.Add(new ElementOption
                            {
                                Id = element.Id,
                                Name = element.Name,
                                Type = "Node"
                            });
                        }
                    }
                }
            }
        }

        // Select first element by default
        if (AvailableElements.Count > 0)
        {
            SelectedElement = AvailableElements[0];
        }
    }

    /// <summary>
    /// Command to run the sensitivity analysis.
    /// </summary>
    [RelayCommand]
    private async Task RunAnalysisAsync()
    {
        if (SelectedElement == null || Model == null)
        {
            StatusMessage = "Please select an element to analyze.";
            return;
        }

        if (Model is not HierarchicalModel)
        {
            StatusMessage = "Sensitivity analysis is only supported for hierarchical (AHP) models.";
            return;
        }

        IsRunning = true;
        StatusMessage = "Running sensitivity analysis...";
        Results.Clear();

        try
        {
            var result = await _sensitivityAnalysisUseCase.Execute(
                Model.Id,
                SelectedElement.Id,
                PerturbationRange);

            ProcessResults(result);
            StatusMessage = "Analysis completed successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Analysis failed: {ex.Message}";
        }
        finally
        {
            IsRunning = false;
        }
    }

    private void ProcessResults(SensitivityResult result)
    {
        Results.Clear();

        foreach (var comparisonResult in result.Results)
        {
            Results.Add(new SensitivityResultRow
            {
                Comparison = $"Comparison {comparisonResult.ComparisonIndex}",
                OriginalWeight = comparisonResult.OriginalWeight,
                PerturbedWeight = comparisonResult.PerturbedWeight,
                WeightChange = comparisonResult.WeightChange,
                RankChange = comparisonResult.RankChange
            });
        }
    }

    /// <summary>
    /// Represents an element that can be selected for sensitivity analysis.
    /// </summary>
    public sealed class ElementOption
    {
        public ElementId Id { get; set; } = ElementId.New();
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }

    /// <summary>
    /// Row data for sensitivity analysis results display.
    /// </summary>
    public sealed class SensitivityResultRow
    {
        public string Comparison { get; set; } = string.Empty;
        public double OriginalWeight { get; set; }
        public double PerturbedWeight { get; set; }
        public double WeightChange { get; set; }
        public int RankChange { get; set; }
    }

    partial void OnModelChanged(IModel? value)
    {
        OnPropertyChanged(nameof(CanRunAnalysis));
        OnPropertyChanged(nameof(HasResults));
        LoadAvailableElements();
    }

    partial void OnSelectedElementChanged(ElementOption? value)
    {
        OnPropertyChanged(nameof(CanRunAnalysis));
    }

    partial void OnIsRunningChanged(bool value)
    {
        OnPropertyChanged(nameof(CanRunAnalysis));
    }

    partial void OnResultsChanged(ObservableCollection<SensitivityResultRow> value)
    {
        OnPropertyChanged(nameof(HasResults));
    }
}