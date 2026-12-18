using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Application.Interfaces;
using System.Collections.ObjectModel;

namespace AHP.Presentation.ViewModels;

/// <summary>
/// View model for the model creation wizard.
/// </summary>
public sealed partial class ModelWizardViewModel : ObservableObject
{
    private readonly ICreateModelUseCase _createModelUseCase;
    private readonly ILocalizationService _localizationService;

    [ObservableProperty]
    private int _currentStep = 0;

    [ObservableProperty]
    private int _totalSteps = 3;

    [ObservableProperty]
    private string _modelName = string.Empty;

    [ObservableProperty]
    private string _goal = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private bool _isAHP = true; // true = AHP (Hierarchical), false = ANP (Network)

    [ObservableProperty]
    private int _criteriaCount = 3;

    [ObservableProperty]
    private int _subCriteriaCount = 0;

    [ObservableProperty]
    private int _alternativesCount = 3;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    /// <summary>
    /// Initializes a new instance of the <see cref="ModelWizardViewModel"/> class.
    /// </summary>
    /// <param name="createModelUseCase">The create model use case.</param>
    /// <param name="localizationService">The localization service.</param>
    public ModelWizardViewModel(
        ICreateModelUseCase createModelUseCase,
        ILocalizationService localizationService)
    {
        _createModelUseCase = createModelUseCase ?? throw new ArgumentNullException(nameof(createModelUseCase));
        _localizationService = localizationService ?? throw new ArgumentNullException(nameof(localizationService));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ModelWizardViewModel"/> class (for design-time).
    /// </summary>
    public ModelWizardViewModel()
    {
        _createModelUseCase = null!;
        _localizationService = null!;
    }

    /// <summary>
    /// Gets whether we're on the first step.
    /// </summary>
    public bool IsFirstStep => CurrentStep == 0;

    /// <summary>
    /// Gets whether we're on the last step.
    /// </summary>
    public bool IsLastStep => CurrentStep == TotalSteps - 1;

    /// <summary>
    /// Gets whether step 0 (Model Type) is visible.
    /// </summary>
    public bool IsStep0Visible => CurrentStep == 0;

    /// <summary>
    /// Gets whether step 1 (Basic Info) is visible.
    /// </summary>
    public bool IsStep1Visible => CurrentStep == 1;

    /// <summary>
    /// Gets whether step 2 (Structure) is visible.
    /// </summary>
    public bool IsStep2Visible => CurrentStep == 2;

    /// <summary>
    /// Gets the step titles for the wizard.
    /// </summary>
    public ObservableCollection<string> StepTitles { get; } = new()
    {
        "Model Type",
        "Basic Info",
        "Structure"
    };

    /// <summary>
    /// Command to go to the next step.
    /// </summary>
    [RelayCommand]
    private void Next()
    {
        if (CurrentStep < TotalSteps - 1)
        {
            if (ValidateCurrentStep())
            {
                CurrentStep++;
                ErrorMessage = string.Empty;
                HasError = false;
                OnPropertyChanged(nameof(IsFirstStep));
                OnPropertyChanged(nameof(IsLastStep));
            }
        }
    }

    /// <summary>
    /// Command to go to the previous step.
    /// </summary>
    [RelayCommand]
    private void Back()
    {
        if (CurrentStep > 0)
        {
            CurrentStep--;
            ErrorMessage = string.Empty;
            HasError = false;
            OnPropertyChanged(nameof(IsFirstStep));
            OnPropertyChanged(nameof(IsLastStep));
        }
    }

    /// <summary>
    /// Command to cancel the wizard.
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        // Handled by the view
    }

    /// <summary>
    /// Command to create the model.
    /// </summary>
    [RelayCommand]
    private async Task CreateAsync()
    {
        if (!ValidateCurrentStep())
        {
            return;
        }

        HasError = false;
        ErrorMessage = string.Empty;

        try
        {
            IModel model;
            if (IsAHP)
            {
                model = await _createModelUseCase.CreateHierarchicalAsync(ModelName, Goal, Description);
            }
            else
            {
                model = await _createModelUseCase.CreateNetworkAsync(ModelName, Goal, Description);
            }

            // TODO: Add structure elements based on counts
            // This would require additional use cases or extending the model

            ModelCreated?.Invoke(this, model);
        }
        catch (Exception ex)
        {
            HasError = true;
            ErrorMessage = ex.Message;
        }
    }

    /// <summary>
    /// Event raised when the model is created successfully.
    /// </summary>
    public event EventHandler<IModel>? ModelCreated;

    /// <summary>
    /// Validates the current wizard step.
    /// </summary>
    private bool ValidateCurrentStep()
    {
        return CurrentStep switch
        {
            0 => true, // Model type step - always valid
            1 => ValidateBasicInfo(),
            2 => ValidateStructure(),
            _ => false
        };
    }

    private bool ValidateBasicInfo()
    {
        if (string.IsNullOrWhiteSpace(ModelName))
        {
            ErrorMessage = "Model name is required.";
            HasError = true;
            return false;
        }

        if (string.IsNullOrWhiteSpace(Goal))
        {
            ErrorMessage = "Decision goal is required.";
            HasError = true;
            return false;
        }

        return true;
    }

    private bool ValidateStructure()
    {
        if (IsAHP)
        {
            if (CriteriaCount < 1)
            {
                ErrorMessage = "At least one criterion is required.";
                HasError = true;
                return false;
            }

            if (AlternativesCount < 1)
            {
                ErrorMessage = "At least one alternative is required.";
                HasError = true;
                return false;
            }
        }
        else
        {
            // ANP validation
            if (CriteriaCount < 2) // Clusters
            {
                ErrorMessage = "ANP models require at least two clusters.";
                HasError = true;
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Command to increase the criteria count.
    /// </summary>
    [RelayCommand]
    private void IncreaseCriteriaCount()
    {
        CriteriaCount++;
        OnPropertyChanged(nameof(CriteriaCount));
    }

    /// <summary>
    /// Command to decrease the criteria count.
    /// </summary>
    [RelayCommand]
    private void DecreaseCriteriaCount()
    {
        if (CriteriaCount > (IsAHP ? 1 : 2))
        {
            CriteriaCount--;
            OnPropertyChanged(nameof(CriteriaCount));
        }
    }

    /// <summary>
    /// Command to increase the sub-criteria count.
    /// </summary>
    [RelayCommand]
    private void IncreaseSubCriteriaCount()
    {
        SubCriteriaCount++;
        OnPropertyChanged(nameof(SubCriteriaCount));
    }

    /// <summary>
    /// Command to decrease the sub-criteria count.
    /// </summary>
    [RelayCommand]
    private void DecreaseSubCriteriaCount()
    {
        if (SubCriteriaCount > 0)
        {
            SubCriteriaCount--;
            OnPropertyChanged(nameof(SubCriteriaCount));
        }
    }

    /// <summary>
    /// Command to increase the alternatives count.
    /// </summary>
    [RelayCommand]
    private void IncreaseAlternativesCount()
    {
        AlternativesCount++;
        OnPropertyChanged(nameof(AlternativesCount));
    }

    /// <summary>
    /// Command to decrease the alternatives count.
    /// </summary>
    [RelayCommand]
    private void DecreaseAlternativesCount()
    {
        if (AlternativesCount > 1)
        {
            AlternativesCount--;
            OnPropertyChanged(nameof(AlternativesCount));
        }
    }

    /// <summary>
    /// Called when CurrentStep changes.
    /// </summary>
    partial void OnCurrentStepChanged(int value)
    {
        OnPropertyChanged(nameof(IsFirstStep));
        OnPropertyChanged(nameof(IsLastStep));
        OnPropertyChanged(nameof(IsStep0Visible));
        OnPropertyChanged(nameof(IsStep1Visible));
        OnPropertyChanged(nameof(IsStep2Visible));
    }
}
