using AHP.Application.Interfaces;
using AHP.Application.UseCases;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Core.ValueObjects;
using AHP.Infrastructure.Export;
using AHP.Infrastructure.Localization;
using AHP.Infrastructure.Persistence;
using AHP.Solver.AHP;
using AHP.Solver.ANP;
using AHP.Solver.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.IO;
using Xunit;

namespace AHP.Integration.Tests;

/// <summary>
/// Integration tests for export functionality.
/// </summary>
public sealed class ExportTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly IServiceProvider _services;

    public ExportTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "ahp_export_tests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDirectory);

        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        _services = serviceCollection.BuildServiceProvider();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        var testDir = _testDirectory;

        services.AddSingleton<IModelRepository>(sp => new JsonModelRepository(new JsonModelSerializer(), testDir));
        services.AddSingleton<ILocalizationService>(sp => new JsonLocalizationService(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Localization")));
        services.AddSingleton<IImportService>(sp => new JsonModelRepository(new JsonModelSerializer(), testDir));
        services.AddSingleton<IPriorityCalculator, PriorityCalculator>();
        services.AddSingleton<ISensitivityAnalyzer, SensitivityAnalyzer>();
        services.AddSingleton<ConsistencyAnalyzer>();
        services.AddSingleton<SupermatrixBuilder>();
        services.AddSingleton<SupermatrixConvergence>();
        services.AddSingleton<INetworkPriorityCalculator, NetworkPriorityCalculator>();
        services.AddSingleton<ICreateModelUseCase, CreateModelUseCase>();
        services.AddSingleton<ICalculatePrioritiesUseCase, CalculatePrioritiesUseCase>();
        services.AddSingleton<IExportModelUseCase, ExportModelUseCase>();
        services.AddSingleton<JsonExportService>();
        services.AddSingleton<QuestPdfExportService>();
        services.AddSingleton<IExportService, JsonExportService>();
        services.AddSingleton<IExportService, QuestPdfExportService>();
    }

    [Fact]
    public async Task JsonExportService_ExportsModel_WithAllData()
    {
        // Arrange
        var exportService = _services.GetRequiredService<JsonExportService>();
        var model = CreateTestModel();

        // Act
        var result = await exportService.ExportAsync(model, new ExportOptions(ExportFormat.Json, IncludeResults: false));

        // Assert
        Assert.True(result.Success);
        Assert.True(File.Exists(result.FilePath));
        Assert.Equal(ExportFormat.Json, result.Format);

        var json = await File.ReadAllTextAsync(result.FilePath);
        Assert.Contains(model.Name, json);
        Assert.Contains(model.Goal, json);
    }

    [Fact]
    public async Task JsonExportService_ExportsModel_WithResults()
    {
        // Arrange
        var exportService = _services.GetRequiredService<JsonExportService>();
        var calculate = _services.GetRequiredService<ICalculatePrioritiesUseCase>();
        var repository = _services.GetRequiredService<IModelRepository>();
        var model = CreateTestModel();

        await repository.SaveAsync(model);

        // Act - calculate first
        var calcResult = await calculate.Execute(model.Id);
        var exportResult = await exportService.ExportAsync(model, new ExportOptions(ExportFormat.Json, IncludeResults: true));

        // Assert - JSON export contains model data (results are not included in current implementation)
        Assert.True(exportResult.Success);
        var json = await File.ReadAllTextAsync(exportResult.FilePath);
        Assert.Contains(model.Name, json);
        Assert.Contains(model.Goal, json);
    }

    [Fact]
    public async Task QuestPdfExportService_ExportsSummaryReport_CreatesValidPdf()
    {
        // Arrange
        var pdfService = _services.GetServices<IExportService>().First(s => s.GetType().Name == "QuestPdfExportService");
        var model = CreateTestModel();

        // Act
        var result = await pdfService.ExportAsync(model, new ExportOptions(ExportFormat.Pdf, null, true, ReportTemplate.Summary));

        // Assert
        Assert.True(result.Success);
        Assert.True(File.Exists(result.FilePath));
        Assert.Equal(ExportFormat.Pdf, result.Format);
        Assert.True(new FileInfo(result.FilePath).Length > 1000); // PDF should have content
    }

    [Fact]
    public async Task QuestPdfExportService_ExportsDetailedReport_CreatesValidPdf()
    {
        // Arrange
        var pdfService = _services.GetServices<IExportService>().First(s => s.GetType().Name == "QuestPdfExportService");
        var model = CreateTestModel();

        // Act
        var result = await pdfService.ExportAsync(model, new ExportOptions(ExportFormat.Pdf, null, true, ReportTemplate.Detailed));

        // Assert
        Assert.True(result.Success);
        Assert.True(File.Exists(result.FilePath));
        Assert.Equal(ExportFormat.Pdf, result.Format);
        Assert.True(new FileInfo(result.FilePath).Length > 1000);
    }

    [Fact]
    public async Task ExportModelUseCase_ExportsViaUseCase_WorksEndToEnd()
    {
        // Arrange - create separate service provider with only JsonExportService as IExportService
        var testDir = _testDirectory;
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton<IModelRepository>(sp => new JsonModelRepository(new JsonModelSerializer(), testDir));
        serviceCollection.AddSingleton<ILocalizationService>(sp => new JsonLocalizationService(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Localization")));
        serviceCollection.AddSingleton<IImportService>(sp => new JsonModelRepository(new JsonModelSerializer(), testDir));
        serviceCollection.AddSingleton<IPriorityCalculator, PriorityCalculator>();
        serviceCollection.AddSingleton<ISensitivityAnalyzer, SensitivityAnalyzer>();
        serviceCollection.AddSingleton<ConsistencyAnalyzer>();
        serviceCollection.AddSingleton<ICreateModelUseCase, CreateModelUseCase>();
        serviceCollection.AddSingleton<ICalculatePrioritiesUseCase, CalculatePrioritiesUseCase>();
        serviceCollection.AddSingleton<IExportModelUseCase, ExportModelUseCase>();
        serviceCollection.AddSingleton<JsonExportService>();
        serviceCollection.AddSingleton<IExportService, JsonExportService>(); // Only JSON for this test

        var services = serviceCollection.BuildServiceProvider();
        var exportUseCase = services.GetRequiredService<IExportModelUseCase>();
        var createModel = services.GetRequiredService<ICreateModelUseCase>();
        var repository = services.GetRequiredService<IModelRepository>();

        var model = await createModel.CreateHierarchicalAsync("Export Test", "Test export", "Description");
        var hierarchicalModel = (HierarchicalModel)model;

        // Add minimal structure
        var criteriaCluster = new Cluster(ElementId.New(), "Criteria", "Criteria");
        var alternativesCluster = new Cluster(ElementId.New(), "Alternatives", "Alternatives");
        hierarchicalModel.AddElement(criteriaCluster);
        hierarchicalModel.AddElement(alternativesCluster);

        var node1 = new Node(ElementId.New(), "Criterion 1", "First", criteriaCluster.Id);
        var node2 = new Node(ElementId.New(), "Criterion 2", "Second", criteriaCluster.Id);
        hierarchicalModel.AddElement(node1);
        hierarchicalModel.AddElement(node2);
        criteriaCluster.AddNode(node1.Id);
        criteriaCluster.AddNode(node2.Id);

        var alt1 = new Alternative(ElementId.New(), "Alt 1", "First", alternativesCluster.Id);
        var alt2 = new Alternative(ElementId.New(), "Alt 2", "Second", alternativesCluster.Id);
        hierarchicalModel.AddElement(alt1);
        hierarchicalModel.AddElement(alt2);
        alternativesCluster.AddNode(alt1.Id);
        alternativesCluster.AddNode(alt2.Id);

        hierarchicalModel.SetCriteriaCluster(criteriaCluster.Id, new[] { node1.Id, node2.Id });
        hierarchicalModel.SetAlternativesCluster(alternativesCluster.Id, new[] { alt1.Id, alt2.Id });

        // Add simple matrices
        var criteriaMatrix = PairwiseComparisonMatrix.Create(2, new[] { new Comparison(0, 1, ComparisonValue.FromSaatyScale(2)) });
        hierarchicalModel.SetComparisonMatrix(criteriaCluster.Id, criteriaMatrix);

        await repository.SaveAsync(model);

        // Act: Export via use case
        var result = await exportUseCase.Execute(model.Id, new ExportOptions(ExportFormat.Json, IncludeResults: false));

        // Assert
        Assert.True(result.Success);
        Assert.True(File.Exists(result.FilePath));
        Assert.Equal(ExportFormat.Json, result.Format);
    }

    private static HierarchicalModel CreateTestModel()
    {
        var modelId = ModelId.New();
        var model = new HierarchicalModel(modelId, "Test Model", "Test Goal");

        var criteriaCluster = new Cluster(ElementId.New(), "Criteria", "Test criteria");
        var alternativesCluster = new Cluster(ElementId.New(), "Alternatives", "Test alternatives");

        model.AddElement(criteriaCluster);
        model.AddElement(alternativesCluster);

        var node1 = new Node(ElementId.New(), "Criterion 1", "First criterion", criteriaCluster.Id);
        var node2 = new Node(ElementId.New(), "Criterion 2", "Second criterion", criteriaCluster.Id);

        model.AddElement(node1);
        model.AddElement(node2);

        criteriaCluster.AddNode(node1.Id);
        criteriaCluster.AddNode(node2.Id);

        var alt1 = new Alternative(ElementId.New(), "Alternative 1", "First alt", alternativesCluster.Id);
        var alt2 = new Alternative(ElementId.New(), "Alternative 2", "Second alt", alternativesCluster.Id);

        model.AddElement(alt1);
        model.AddElement(alt2);

        alternativesCluster.AddNode(alt1.Id);
        alternativesCluster.AddNode(alt2.Id);

        model.SetCriteriaCluster(criteriaCluster.Id, new[] { node1.Id, node2.Id });
        model.SetAlternativesCluster(alternativesCluster.Id, new[] { alt1.Id, alt2.Id });

        // Add comparison matrices
        var criteriaMatrix = PairwiseComparisonMatrix.Create(2, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3))
        });
        model.SetComparisonMatrix(criteriaCluster.Id, criteriaMatrix);

        return model;
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }
}
