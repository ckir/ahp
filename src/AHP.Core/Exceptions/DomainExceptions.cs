namespace AHP.Core.Exceptions;

/// <summary>
/// Base exception for AHP/ANP domain errors.
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    protected DomainException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    protected DomainException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a model validation fails.
/// </summary>
public sealed class ModelValidationException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ModelValidationException"/> class.
    /// </summary>
    /// <param name="errors">The validation errors.</param>
    public ModelValidationException(IReadOnlyList<string> errors)
        : base($"Model validation failed: {string.Join("; ", errors)}")
    {
        Errors = errors;
    }

    /// <summary>
    /// Gets the validation errors.
    /// </summary>
    public IReadOnlyList<string> Errors { get; }
}

/// <summary>
/// Exception thrown when a comparison matrix is invalid.
/// </summary>
public sealed class InvalidComparisonMatrixException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidComparisonMatrixException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidComparisonMatrixException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidComparisonMatrixException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public InvalidComparisonMatrixException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Exception thrown when a consistency ratio exceeds acceptable thresholds.
/// </summary>
public sealed class ConsistencyThresholdException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConsistencyThresholdException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="consistencyRatio">The actual consistency ratio.</param>
    /// <param name="threshold">The threshold that was exceeded.</param>
    public ConsistencyThresholdException(string message, double consistencyRatio, double threshold)
        : base(message)
    {
        ConsistencyRatio = consistencyRatio;
        Threshold = threshold;
    }

    /// <summary>
    /// Gets the actual consistency ratio.
    /// </summary>
    public double ConsistencyRatio { get; }

    /// <summary>
    /// Gets the threshold that was exceeded.
    /// </summary>
    public double Threshold { get; }
}

/// <summary>
/// Exception thrown when an element is not found in the model.
/// </summary>
public sealed class ElementNotFoundException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ElementNotFoundException"/> class.
    /// </summary>
    /// <param name="elementId">The element identifier that was not found.</param>
    public ElementNotFoundException(Models.ElementId elementId)
        : base($"Element with ID {elementId} was not found in the model.")
    {
        ElementId = elementId;
    }

    /// <summary>
    /// Gets the element identifier that was not found.
    /// </summary>
    public Models.ElementId ElementId { get; }
}

/// <summary>
/// Exception thrown when an operation is not valid for the current model state.
/// </summary>
public sealed class InvalidModelStateException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InvalidModelStateException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public InvalidModelStateException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when a numerical computation fails to converge.
/// </summary>
public sealed class ConvergenceException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConvergenceException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="iterations">The number of iterations attempted.</param>
    /// <param name="tolerance">The tolerance that was not met.</param>
    public ConvergenceException(string message, int iterations, double tolerance)
        : base(message)
    {
        Iterations = iterations;
        Tolerance = tolerance;
    }

    /// <summary>
    /// Gets the number of iterations attempted.
    /// </summary>
    public int Iterations { get; }

    /// <summary>
    /// Gets the tolerance that was not met.
    /// </summary>
    public double Tolerance { get; }
}
