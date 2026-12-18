using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AHP.Infrastructure.Logging;
using AHP.Presentation;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

/// <summary>
/// Entry point for the AHP/ANP Decision Analysis application.
/// </summary>
public static class Program
{
    /// <summary>
    /// Initializes and runs the Avalonia application.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public static void Main(string[] args)
    {
        // Initialize logging first
        var services = new ServiceCollection();
        services.AddAHPLogging();

        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<AHP.Application.Logging.IAppLogger>();

        logger.Information("Starting AHP Decision Analysis application");

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            logger.Information("Application shut down normally");
        }
        catch (Exception ex)
        {
            logger.Error(ex, "Application terminated unexpectedly");
            throw;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    /// <summary>
    /// Builds the Avalonia application.
    /// </summary>
    /// <returns>The configured AppBuilder.</returns>
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}