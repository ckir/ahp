namespace AHP.Application.Logging;

/// <summary>
/// Application logging abstraction.
/// </summary>
public interface IAppLogger
{
    /// <summary>
    /// Logs a debug message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="args">Optional arguments for message formatting.</param>
    void Debug(string message, params object?[] args);

    /// <summary>
    /// Logs an information message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="args">Optional arguments for message formatting.</param>
    void Information(string message, params object?[] args);

    /// <summary>
    /// Logs a warning message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="args">Optional arguments for message formatting.</param>
    void Warning(string message, params object?[] args);

    /// <summary>
    /// Logs an error message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="args">Optional arguments for message formatting.</param>
    void Error(string message, params object?[] args);

    /// <summary>
    /// Logs an error message with an exception.
    /// </summary>
    /// <param name="exception">The exception to log.</param>
    /// <param name="message">The message to log.</param>
    /// <param name="args">Optional arguments for message formatting.</param>
    void Error(Exception exception, string message, params object?[] args);

    /// <summary>
    /// Logs a critical/fatal message.
    /// </summary>
    /// <param name="message">The message to log.</param>
    /// <param name="args">Optional arguments for message formatting.</param>
    void Critical(string message, params object?[] args);

    /// <summary>
    /// Creates a scoped logger with additional context.
    /// </summary>
    /// <param name="propertyName">The property name.</param>
    /// <param name="value">The property value.</param>
    /// <returns>A scoped logger.</returns>
    IAppLogger ForContext(string propertyName, object value);

    /// <summary>
    /// Creates a scoped logger with multiple context properties.
    /// </summary>
    /// <param name="properties">The properties to add.</param>
    /// <returns>A scoped logger.</returns>
    IAppLogger ForContext(IEnumerable<KeyValuePair<string, object>> properties);
}
