namespace AHP.Application.Validators;

using AHP.Core.Models;
using AHP.Core.ValueObjects;
using FluentValidation;

/// <summary>
/// Validator for pairwise comparisons.
/// </summary>
public sealed class ComparisonValidator : AbstractValidator<Comparison>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ComparisonValidator"/> class.
    /// </summary>
    public ComparisonValidator()
    {
        RuleFor(c => c.RowIndex).GreaterThanOrEqualTo(0).WithMessage("Row index must be non-negative.");
        RuleFor(c => c.ColumnIndex).GreaterThanOrEqualTo(0).WithMessage("Column index must be non-negative.");
        RuleFor(c => c.RowIndex).NotEqual(c => c.ColumnIndex).WithMessage("Row and column indices must be different.");
        RuleFor(c => c.Value.Value).GreaterThan(0).WithMessage("Comparison value must be positive.");
    }
}

/// <summary>
/// Validator for comparison values on the Saaty scale.
/// </summary>
public sealed class SaatyScaleValidator : AbstractValidator<ComparisonValue>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaatyScaleValidator"/> class.
    /// </summary>
    public SaatyScaleValidator()
    {
        RuleFor(v => v.Value).GreaterThan(0).WithMessage("Comparison value must be positive.");
        RuleFor(v => v.Value).LessThanOrEqualTo(9).When(v => v.Value >= 1).WithMessage("Saaty scale values must be between 1 and 9.");
    }
}
