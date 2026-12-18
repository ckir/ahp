namespace AHP.Infrastructure.Logging;

using AHP.Application.Logging;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

/// <summary>
/// Extension methods for registering logging services.
/// </summary>
public static class LoggingServiceCollectionExtensions
{
    /// <summary>
    /// Adds Serilog logging to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="logDirectory">Optional custom log directory.</param>
    /// <param name="minimumLevel">The minimum log level.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddAHPLogging(
        this IServiceCollection services,
        string? logDirectory = null,
        Serilog.Events.LogEventLevel minimumLevel = Serilog.Events.LogEventLevel.Debug)
    {
        var logger = LoggingConfiguration.CreateLogger(logDirectory, minimumLevel);
        Log.Logger = logger;

        services.AddSingleton<ILogger>(logger);
        services.AddSingleton<IAppLogger>(sp => new SerilogLogger(logger));

        return services;
    }
}
