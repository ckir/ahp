using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using AHP.Application.Interfaces;
using AHP.Application.UseCases;
using AHP.Application.Logging;
using AHP.Core.Interfaces;
using AHP.Infrastructure.Logging;
using AHP.Infrastructure.Persistence;
using AHP.Infrastructure.Export;
using AHP.Infrastructure.Localization;
using AHP.Presentation;
using AHP.Presentation.Services;
using AHP.Presentation.ViewModels;
using AHP.Solver.AHP;
using AHP.Solver.ANP;
using AHP.Solver.Interfaces;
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
        ConfigureServices(services);

        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<IAppLogger>();

        logger.Information("Starting AHP Decision Analysis application");

        try
        {
            // Set the service provider for the application
            if (Avalonia.Application.Current is App app)
            {
                app.Services = serviceProvider;
            }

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
    /// Configures the dependency injection services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    private static void ConfigureServices(IServiceCollection services)
    {
        // Logging
        services.AddAHPLogging();

        // Core services
        services.AddSingleton<IModelRepository, JsonModelRepository>();
        services.AddSingleton<ILocalizationService, JsonLocalizationService>();

        // Solver services
        services.AddSingleton<IPriorityCalculator, PriorityCalculator>();
        services.AddSingleton<ISensitivityAnalyzer, SensitivityAnalyzer>();
        services.AddSingleton<ConsistencyAnalyzer>();
        services.AddSingleton<SupermatrixBuilder>();
        services.AddSingleton<SupermatrixConvergence>();
        services.AddSingleton<INetworkPriorityCalculator, NetworkPriorityCalculator>();

        // Application use cases
        services.AddSingleton<ICreateModelUseCase, CreateModelUseCase>();
        services.AddSingleton<ICalculatePrioritiesUseCase, CalculatePrioritiesUseCase>();
        services.AddSingleton<UpdateComparisonUseCase>();
        services.AddSingleton<IRunSensitivityAnalysisUseCase, RunSensitivityAnalysisUseCase>();
        services.AddSingleton<IExportModelUseCase, ExportModelUseCase>();
        services.AddSingleton<ImportModelUseCase>();

        // Export services
        services.AddSingleton<IExportService, JsonExportService>();
        services.AddSingleton<IExportService, QuestPdfExportService>();

        // View models
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<ModelWizardViewModel>();
        services.AddTransient<MatrixEditorViewModel>(sp => new MatrixEditorViewModel(
            sp.GetRequiredService<IPriorityCalculator>(), 3));
        services.AddTransient<ResultsViewModel>();
        services.AddTransient<SensitivityViewModel>();

        // UI Services
        services.AddTransient<IDialogService>(sp => new DialogService()); // Will be set after window creation
        services.AddSingleton<INavigationService, NavigationService>();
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
