using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AHP.Application.Interfaces;
using AHP.Application.UseCases;
using AHP.Application.DTOs;
using AHP.Core.Models;
using AHP.Core.Interfaces;
using AHP.Solver.Interfaces;
using System.Globalization;

namespace AHP.Presentation.ViewModels;

/// <summary>
/// View model for the main window.
/// </summary>
public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly ICreateModelUseCase _createModelUseCase;
    private readonly ICalculatePrioritiesUseCase _calculatePrioritiesUseCase;
    private readonly IExportModelUseCase _exportModelUseCase;
    private readonly ILocalizationService _localizationService;
    private readonly IModelRepository _modelRepository;

    [ObservableProperty]
    private IModel? _currentModel;

    [ObservableProperty]
    private PriorityCalculationResult? _results;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private string _appTitle = "AHP/ANP Decision Analysis";

    [ObservableProperty]
    private MainViewType _currentView = MainViewType.Wizard;

    [ObservableProperty]
    private object? _currentViewContent;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// </summary>
    /// <param name="createModelUseCase">The create model use case.</param>
    /// <param name="calculatePrioritiesUseCase">The calculate priorities use case.</param>
    /// <param name="exportModelUseCase">The export model use case.</param>
    /// <param name="localizationService">The localization service.</param>
    /// <param name="modelRepository">The model repository.</param>
    public MainWindowViewModel(
        ICreateModelUseCase createModelUseCase,
        ICalculatePrioritiesUseCase calculatePrioritiesUseCase,
        IExportModelUseCase exportModelUseCase,
        ILocalizationService localizationService,
        IModelRepository modelRepository)
    {
        _createModelUseCase = createModelUseCase ?? throw new ArgumentNullException(nameof(createModelUseCase));
        _calculatePrioritiesUseCase = calculatePrioritiesUseCase ?? throw new ArgumentNullException(nameof(calculatePrioritiesUseCase));
        _exportModelUseCase = exportModelUseCase ?? throw new ArgumentNullException(nameof(exportModelUseCase));
        _localizationService = localizationService ?? throw new ArgumentNullException(nameof(localizationService));
        _modelRepository = modelRepository ?? throw new ArgumentNullException(nameof(modelRepository));
        
        UpdateCurrentViewContent();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class with default parameters (for design-time).
    /// </summary>
    public MainWindowViewModel()
    {
        // Design-time constructor
        _createModelUseCase = null!;
        _calculatePrioritiesUseCase = null!;
        _exportModelUseCase = null!;
        _localizationService = null!;
        _modelRepository = null!;
        
        UpdateCurrentViewContent();
    }

    /// <summary>
    /// Gets the current model name.
    /// </summary>
    public string CurrentModelName => CurrentModel?.Name ?? "No model loaded";

    /// <summary>
    /// Gets the current model type description.
    /// </summary>
    public string CurrentModelType => CurrentModel switch
    {
        HierarchicalModel => "Hierarchical (AHP)",
        NetworkModel => "Network (ANP)",
        _ => "Unknown"
    };

    /// <summary>
    /// Gets the current model status.
    /// </summary>
    public string CurrentModelStatus
    {
        get
        {
            if (CurrentModel == null) return "No model";
            if (Results == null) return "Not calculated";
            return Results.Converged ? "Calculated" : "Calculated (warnings)";
        }
    }

    private void UpdateCurrentViewContent()
    {
        CurrentViewContent = CurrentView switch
        {
            MainViewType.Wizard => new Views.ModelWizardView(),
            MainViewType.Matrix => new Views.MatrixEditorView(),
            MainViewType.Results => new Views.ResultsView(),
            MainViewType.Sensitivity => new Views.SensitivityView(),
            _ => new Views.ModelWizardView()
        };
        
        // If we have a model and showing results/sensitivity, update the view models
        if (CurrentModel != null)
        {
            if (CurrentViewContent is Views.ResultsView resultsView && resultsView.DataContext is ResultsViewModel resultsVm)
            {
                resultsVm.UpdateResults(Results!, CurrentModel);
            }
            else if (CurrentViewContent is Views.SensitivityView sensitivityView && sensitivityView.DataContext is SensitivityViewModel sensitivityVm)
            {
                sensitivityVm.SetModel(CurrentModel);
            }
            else if (CurrentViewContent is Views.MatrixEditorView matrixView && matrixView.DataContext is MatrixEditorViewModel matrixVm)
            {
                // Matrix editor would need to be configured based on the current model
            }
        }
    }

    /// <summary>
    /// Command to create a new model (shows wizard).
    /// </summary>
    [RelayCommand]
    private async Task NewModelAsync()
    {
        StatusMessage = "Creating new model...";
        CurrentView = MainViewType.Wizard;
        UpdateCurrentViewContent();
        
        // TODO: Show wizard dialog to get model details
        // For now, create a simple hierarchical model
        try
        {
            var model = await _createModelUseCase.CreateHierarchicalAsync(
                "New Model",
                "Select the best option",
                "Created via wizard");

            CurrentModel = model;
            Results = null;
            StatusMessage = $"Model '{model.Name}' created successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error creating model: {ex.Message}";
        }
    }

    /// <summary>
    /// Command to show the model wizard.
    /// </summary>
    [RelayCommand]
    private void ShowWizard()
    {
        CurrentView = MainViewType.Wizard;
        UpdateCurrentViewContent();
        StatusMessage = "Model Wizard";
    }

    /// <summary>
    /// Command to show the matrix editor.
    /// </summary>
    [RelayCommand]
    private void ShowMatrixEditor()
    {
        CurrentView = MainViewType.Matrix;
        UpdateCurrentViewContent();
        StatusMessage = "Matrix Editor";
    }

    /// <summary>
    /// Command to show the results view.
    /// </summary>
    [RelayCommand]
    private void ShowResults()
    {
        CurrentView = MainViewType.Results;
        UpdateCurrentViewContent();
        StatusMessage = "Results View";
    }

    /// <summary>
    /// Command to show the sensitivity analysis view.
    /// </summary>
    [RelayCommand]
    private void ShowSensitivity()
    {
        CurrentView = MainViewType.Sensitivity;
        UpdateCurrentViewContent();
        StatusMessage = "Sensitivity Analysis";
    }

    /// <summary>
    /// Command to calculate priorities for the current model.
    /// </summary>
    [RelayCommand]
    private async Task CalculateAsync()
    {
        if (CurrentModel == null)
        {
            StatusMessage = "No model loaded.";
            return;
        }

        StatusMessage = "Calculating priorities...";
        
        try
        {
            var result = await _calculatePrioritiesUseCase.Execute(CurrentModel.Id);
            Results = result;
            
            // Update results view if visible
            if (CurrentViewContent is Views.ResultsView resultsView && resultsView.DataContext is ResultsViewModel resultsVm)
            {
                resultsVm.UpdateResults(result, CurrentModel);
            }
            
            StatusMessage = result.Converged 
                ? "Calculation completed successfully." 
                : "Calculation completed with warnings (did not converge).";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Calculation error: {ex.Message}";
        }
    }

    /// <summary>
    /// Command to export the current model.
    /// </summary>
    /// <param name="format">The export format (JSON or PDF).</param>
    [RelayCommand]
    private async Task ExportAsync(ExportFormat format)
    {
        if (CurrentModel == null)
        {
            StatusMessage = "No model to export.";
            return;
        }

        StatusMessage = $"Exporting to {format}...";
        
        try
        {
            var options = new ExportOptions(format, IncludeResults: Results != null);
            var result = await _exportModelUseCase.Execute(CurrentModel.Id, options);
            
            if (result.Success)
            {
                StatusMessage = $"Exported successfully to {result.FilePath}";
            }
            else
            {
                StatusMessage = $"Export failed: {result.ErrorMessage}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Export error: {ex.Message}";
        }
    }

    /// <summary>
    /// Command to open a model.
    /// </summary>
    [RelayCommand]
    private async Task OpenModelAsync()
    {
        // TODO: Implement file dialog
        StatusMessage = "Open model not yet implemented";
    }

    /// <summary>
    /// Command to save the current model.
    /// </summary>
    [RelayCommand]
    private async Task SaveModelAsync()
    {
        if (CurrentModel == null)
        {
            StatusMessage = "No model to save.";
            return;
        }
        
        StatusMessage = "Save model not yet implemented";
    }

    /// <summary>
    /// Command to save the current model as.
    /// </summary>
    [RelayCommand]
    private async Task SaveModelAsAsync()
    {
        if (CurrentModel == null)
        {
            StatusMessage = "No model to save.";
            return;
        }
        
        StatusMessage = "Save model as not yet implemented";
    }

    /// <summary>
    /// Command to undo.
    /// </summary>
    [RelayCommand]
    private void Undo()
    {
        StatusMessage = "Undo not yet implemented";
    }

    /// <summary>
    /// Command to redo.
    /// </summary>
    [RelayCommand]
    private void Redo()
    {
        StatusMessage = "Redo not yet implemented";
    }

    /// <summary>
    /// Command to exit the application.
    /// </summary>
    [RelayCommand]
    private void Exit()
    {
        // Handled by the view
        Environment.Exit(0);
    }

    /// <summary>
    /// Command to show about dialog.
    /// </summary>
    [RelayCommand]
    private void About()
    {
        StatusMessage = "AHP/ANP Decision Analysis v1.0";
    }

    /// <summary>
    /// Changes the application language.
    /// </summary>
    /// <param name="cultureCode">The culture code (e.g., "en", "de", "zh-Hans").</param>
    [RelayCommand]
    private void ChangeLanguage(string cultureCode)
    {
        if (string.IsNullOrWhiteSpace(cultureCode))
        {
            return;
        }

        try
        {
            var culture = new CultureInfo(cultureCode);
            _localizationService.GetString("AppTitle", culture); // Validate culture is supported
            
            // In a real implementation, this would trigger a UI culture change
            // For now, we just update the status
            StatusMessage = $"Language changed to {culture.DisplayName}";
            
            // Trigger UI refresh for localized properties
            OnPropertyChanged(nameof(AppTitle));
        }
        catch (CultureNotFoundException)
        {
            StatusMessage = $"Unsupported language: {cultureCode}";
        }
    }

    /// <summary>
    /// Gets the list of supported cultures for the language menu.
    /// </summary>
    public IEnumerable<string> SupportedCultures => _localizationService?.GetSupportedCultures() ?? [];

    /// <summary>
    /// Called when CurrentView changes.
    /// </summary>
    partial void OnCurrentViewChanged(MainViewType value)
    {
        UpdateCurrentViewContent();
    }

    /// <summary>
    /// Called when CurrentModel changes.
    /// </summary>
    partial void OnCurrentModelChanged(IModel? value)
    {
        OnPropertyChanged(nameof(CurrentModelName));
        OnPropertyChanged(nameof(CurrentModelType));
        OnPropertyChanged(nameof(CurrentModelStatus));
        UpdateCurrentViewContent();
    }

    /// <summary>
    /// Called when Results changes.
    /// </summary>
    partial void OnResultsChanged(PriorityCalculationResult? value)
    {
        OnPropertyChanged(nameof(CurrentModelStatus));
        if (CurrentViewContent is Views.ResultsView resultsView && resultsView.DataContext is ResultsViewModel resultsVm && value != null)
        {
            resultsVm.UpdateResults(value, CurrentModel!);
        }
    }
}

/// <summary>
/// Enum representing the main view types.
/// </summary>
public enum MainViewType
{
    /// <summary>Model creation wizard.</summary>
    Wizard,
    /// <summary>Matrix editor for pairwise comparisons.</summary>
    Matrix,
    /// <summary>Results view showing priorities.</summary>
    Results,
    /// <summary>Sensitivity analysis view.</summary>
    Sensitivity
}