namespace AHP.Infrastructure.Logging;

using AHP.Application.Logging;
using Serilog;
using Serilog.Context;
using System.Collections.Generic;

/// <summary>
/// Serilog implementation of <see cref="IAppLogger"/>.
/// </summary>
public sealed class SerilogLogger : IAppLogger
{
    private readonly ILogger _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="SerilogLogger"/> class.
    /// </summary>
    /// <param name="logger">The Serilog logger instance.</param>
    public SerilogLogger(ILogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public void Debug(string message, params object?[] args)
    {
        _logger.Debug(message, args);
    }

    /// <inheritdoc/>
    public void Information(string message, params object?[] args)
    {
        _logger.Information(message, args);
    }

    /// <inheritdoc/>
    public void Warning(string message, params object?[] args)
    {
        _logger.Warning(message, args);
    }

    /// <inheritdoc/>
    public void Error(string message, params object?[] args)
    {
        _logger.Error(message, args);
    }

    /// <inheritdoc/>
    public void Error(Exception exception, string message, params object?[] args)
    {
        _logger.Error(exception, message, args);
    }

    /// <inheritdoc/>
    public void Critical(string message, params object?[] args)
    {
        _logger.Fatal(message, args);
    }

    /// <inheritdoc/>
    public IAppLogger ForContext(string propertyName, object value)
    {
        var contextualLogger = _logger.ForContext(propertyName, value, true);
        return new SerilogLogger(contextualLogger);
    }

    /// <inheritdoc/>
    public IAppLogger ForContext(IEnumerable<KeyValuePair<string, object>> properties)
    {
        var contextualLogger = _logger;
        foreach (var (key, value) in properties)
        {
            contextualLogger = contextualLogger.ForContext(key, value, true);
        }
        return new SerilogLogger(contextualLogger);
    }
}

/// <summary>
/// Configures and provides the Serilog logger.
/// </summary>
public static class LoggingConfiguration
{
    /// <summary>
    /// Creates and configures the Serilog logger with file and console sinks.
    /// </summary>
    /// <param name="logDirectory">Optional custom log directory. Defaults to application data folder.</param>
    /// <param name="minimumLevel">The minimum log level (default: Debug).</param>
    /// <returns>The configured Serilog logger.</returns>
    public static ILogger CreateLogger(string? logDirectory = null, Serilog.Events.LogEventLevel minimumLevel = Serilog.Events.LogEventLevel.Debug)
    {
        var baseDirectory = logDirectory ?? GetDefaultLogDirectory();

        Directory.CreateDirectory(baseDirectory);

        var logPath = Path.Combine(baseDirectory, "ahp-.log");

        return new LoggerConfiguration()
            .MinimumLevel.Is(minimumLevel)
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}",
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .CreateLogger();
    }

    /// <summary>
    /// Gets the default log directory for the application.
    /// </summary>
    /// <returns>The log directory path.</returns>
    private static string GetDefaultLogDirectory()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return Path.Combine(appData, "AHP", "Logs");
    }
}
