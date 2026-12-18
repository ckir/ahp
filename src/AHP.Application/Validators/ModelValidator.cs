namespace AHP.Application.Validators;

using AHP.Core.Interfaces;
using AHP.Core.Models;
using FluentValidation;

/// <summary>
/// Validator for AHP/ANP models.
/// </summary>
public sealed class ModelValidator : AbstractValidator<IModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModelValidator"/> class.
    /// </summary>
    public ModelValidator()
    {
        RuleFor(m => m.Id).NotEqual(ModelId.New()).WithMessage("Model ID must be set.");
        RuleFor(m => m.Name).NotEmpty().WithMessage("Model name is required.");
        RuleFor(m => m.Goal).NotEmpty().WithMessage("Goal is required.");
        RuleFor(m => m.CreatedAt).NotEqual(default(DateTime)).WithMessage("CreatedAt must be set.");
    }
}

/// <summary>
/// Validator for hierarchical models.
/// </summary>
public sealed class HierarchicalModelValidator : AbstractValidator<IModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="HierarchicalModelValidator"/> class.
    /// </summary>
    public HierarchicalModelValidator()
    {
        Include(new ModelValidator());

        RuleFor(m => m).Must(m => m is HierarchicalModel).WithMessage("Model must be a hierarchical model.");

        When(m => m is HierarchicalModel hm, () =>
        {
            RuleFor(m => ((HierarchicalModel)m).CriteriaClusterId).NotNull().WithMessage("Criteria cluster is required.");
            RuleFor(m => ((HierarchicalModel)m).AlternativesClusterId).NotNull().WithMessage("Alternatives cluster is required.");
            RuleFor(m => ((HierarchicalModel)m).CriteriaIds).NotEmpty().WithMessage("At least one criterion is required.");
            RuleFor(m => ((HierarchicalModel)m).AlternativeIds).NotEmpty().WithMessage("At least one alternative is required.");
            RuleFor(m => ((HierarchicalModel)m).ComparisonMatrices).NotEmpty().WithMessage("At least one comparison matrix is required.");

            RuleForEach(m => ((HierarchicalModel)m).ComparisonMatrices.Values)
                .SetValidator(new ComparisonMatrixValidator());
        });
    }
}

/// <summary>
/// Validator for network models.
/// </summary>
public sealed class NetworkModelValidator : AbstractValidator<IModel>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkModelValidator"/> class.
    /// </summary>
    public NetworkModelValidator()
    {
        Include(new ModelValidator());

        RuleFor(m => m).Must(m => m is NetworkModel).WithMessage("Model must be a network model.");

        When(m => m is NetworkModel nm, () =>
        {
            RuleFor(m => ((NetworkModel)m).ClusterOrder).NotEmpty().WithMessage("At least one cluster is required.");
            RuleFor(m => ((NetworkModel)m).ClusterOrder.Count).GreaterThanOrEqualTo(2).WithMessage("ANP model requires at least two clusters.");
        });
    }
}

/// <summary>
/// Validator for pairwise comparison matrices.
/// </summary>
public sealed class ComparisonMatrixValidator : AbstractValidator<PairwiseComparisonMatrix>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ComparisonMatrixValidator"/> class.
    /// </summary>
    public ComparisonMatrixValidator()
    {
        RuleFor(m => m.Size).GreaterThanOrEqualTo(2).WithMessage("Matrix size must be at least 2.");
        RuleFor(m => m.IsReciprocal).Equal(true).WithMessage("Matrix must be reciprocal.");
        RuleFor(m => m.Comparisons).NotEmpty().WithMessage("Matrix must have at least one comparison.");
    }
}
