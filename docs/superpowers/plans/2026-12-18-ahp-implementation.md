# AHP Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a multiplatform desktop AHP/ANP application with Avalonia UI, 14-language support, PDF/JSON export, and PolyForm Noncommercial 1.0.0 licensing.

**Architecture:** Modular Monolith with 5 modules (Core, Solver, Application, Infrastructure, Presentation) using Avalonia MVVM with CommunityToolkit.Mvvm. Domain-driven design with clear module boundaries.

**Tech Stack:** .NET 11, Avalonia 11, QuestPDF, CommunityToolkit.Mvvm, xUnit, FluentAssertions, Microsoft.Extensions.Localization, System.Text.Json

**Spec:** docs/superpowers/specs/2026-12-18-ahp-design.md

## Global Constraints

- Target Framework: net11.0 (or net9.0 if 11 not released)
- License: PolyForm Noncommercial 1.0.0 - LICENSE.txt in repo root
- All public APIs must have XML documentation (`<summary>`, `<param>`, `<returns>`, `<exception>`)
- Languages: cs, de, es, fr, it, ja, ko, pl, pt-BR, ru, tr, zh-Hans, zh-Hant, el (14 total)
- Platforms: Windows, macOS, Linux (no platform-specific code)
- Math: Custom implementation (no GPL dependencies), validated against Saaty's published Random Index values
- CI: GitHub Actions for build, test, pack on PR + main

## Review Focus

1. **Incomplete pairwise matrices** - User submits partial comparisons; system must handle gracefully with clear validation messages, not crash
2. **Consistency Ratio > 0.1** - High inconsistency should warn but not block; results flagged with confidence indicator
3. **ANP supermatrix convergence** - Limit power iteration may not converge; need max iterations + tolerance + fallback
4. **Localization missing keys** - Runtime language switch with missing translation must fallback to English, not throw
5. **Large model performance** - 100+ element models must compute in <2s; eigenvector power iteration needs optimization

---

### Task 1: Repository Setup and Solution Structure

**Files:**
- Create: `src/AHP.Core/AHP.Core.csproj`
- Create: `src/AHP.Solver/AHP.Solver.csproj`
- Create: `src/AHP.Application/AHP.Application.csproj`
- Create: `src/AHP.Infrastructure/AHP.Infrastructure.csproj`
- Create: `src/AHP.Presentation/AHP.Presentation.csproj`
- Create: `src/AHP.Tests/AHP.Tests.csproj`
- Create: `AHP.sln`
- Create: `Directory.Build.props`
- Create: `Directory.Build.targets`
- Create: `LICENSE.txt` (PolyForm Noncommercial 1.0.0)
- Create: `.editorconfig`
- Create: `nuget.config`

**Interfaces:**
- Produces: Solution structure, shared build configuration, license file

- [ ] **Step 1: Create solution and project files**

```xml
<!-- Directory.Build.props -->
<Project>
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
    <NoWarn>$(NoWarn);1591</NoWarn>
  </PropertyGroup>
</Project>
```

- [ ] **Step 2: Add project references in solution**

```bash
dotnet sln add src/AHP.Core/AHP.Core.csproj
dotnet sln add src/AHP.Solver/AHP.Solver.csproj
dotnet sln add src/AHP.Application/AHP.Application.csproj
dotnet sln add src/AHP.Infrastructure/AHP.Infrastructure.csproj
dotnet sln add src/AHP.Presentation/AHP.Presentation.csproj
dotnet sln add src/AHP.Tests/AHP.Tests.csproj
```

- [ ] **Step 3: Add PolyForm Noncommercial 1.0.0 license**

Download from https://polyformproject.org/licenses/noncommercial/1.0.0/

- [ ] **Step 4: Verify build**

Run: `dotnet build`
Expected: PASS (empty projects compile)

- [ ] **Step 5: Commit**

```bash
git add .
git commit -m "chore: initialize solution structure with 5 modules"
```

---

### Task 2: Core Domain Models (AHP.Core)

**Files:**
- Create: `src/AHP.Core/Models/Model.cs`
- Create: `src/AHP.Core/Models/HierarchicalModel.cs`
- Create: `src/AHP.Core/Models/NetworkModel.cs`
- Create: `src/AHP.Core/Models/Cluster.cs`
- Create: `src/AHP.Core/Models/Node.cs`
- Create: `src/AHP.Core/Models/Element.cs`
- Create: `src/AHP.Core/Models/Alternative.cs`
- Create: `src/AHP.Core/Models/PairwiseComparisonMatrix.cs`
- Create: `src/AHP.Core/Models/Comparison.cs`
- Create: `src/AHP.Core/Models/PriorityVector.cs`
- Create: `src/AHP.Core/Models/ConsistencyRatio.cs`
- Create: `src/AHP.Core/Models/ModelId.cs`
- Create: `src/AHP.Core/Models/ElementId.cs`
- Create: `src/AHP.Core/ValueObjects/ComparisonValue.cs`
- Create: `src/AHP.Core/ValueObjects/Weight.cs`
- Create: `src/AHP.Core/Interfaces/IModel.cs`
- Create: `src/AHP.Core/Interfaces/IElement.cs`
- Create: `src/AHP.Core/Exceptions/DomainExceptions.cs`
- Create: `src/AHP.Core/AHP.Core.csproj` (update with package refs)

**Interfaces:**
- Consumes: Solution structure from Task 1
- Produces: Domain entities, value objects, interfaces for all modules

- [ ] **Step 1: Write failing tests for core domain**

```csharp
// tests/AHP.Core.Tests/Models/PairwiseComparisonMatrixTests.cs
[Fact]
public void Create_WithValidComparisons_ReturnsMatrix()
{
    var matrix = PairwiseComparisonMatrix.Create(3, new[] { 
        new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
        new Comparison(0, 2, ComparisonValue.FromSaatyScale(5)),
        new Comparison(1, 2, ComparisonValue.FromSaatyScale(2))
    });
    Assert.Equal(3, matrix.Size);
    Assert.True(matrix.IsReciprocal);
}

[Fact]
public void ConsistencyRatio_WithPerfectConsistency_ReturnsZero()
{
    // 3x3 matrix with perfect consistency: a12=3, a13=9, a23=3
    var matrix = PairwiseComparisonMatrix.Create(3, new[] {
        new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
        new Comparison(0, 2, ComparisonValue.FromSaatyScale(9)),
        new Comparison(1, 2, ComparisonValue.FromSaatyScale(3))
    });
    var cr = matrix.CalculateConsistencyRatio();
    Assert.Equal(0.0, cr.Value, 6);
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test src/AHP.Tests/AHP.Tests.csproj --filter "FullyQualifiedName~PairwiseComparisonMatrixTests"`
Expected: FAIL (types not defined)

- [ ] **Step 3: Implement domain models**

Key signatures:

```csharp
// ComparisonValue.cs - Saaty 1-9 scale with reciprocals
public readonly record struct ComparisonValue
{
    public double Value { get; }
    private ComparisonValue(double value) => Value = value;
    public static ComparisonValue FromSaatyScale(int scale) => new(scale);
    public static ComparisonValue FromDouble(double value) => new(value);
    public ComparisonValue Reciprocal() => new(1.0 / Value);
    public static implicit operator double(ComparisonValue v) => v.Value;
}

// PairwiseComparisonMatrix.cs
public sealed class PairwiseComparisonMatrix
{
    public int Size { get; }
    public bool IsComplete { get; }
    public bool IsReciprocal { get; }
    public IReadOnlyList<Comparison> Comparisons { get; }
    
    public static PairwiseComparisonMatrix Create(int size, IEnumerable<Comparison> comparisons)
    public ConsistencyRatio CalculateConsistencyRatio()
    public double[,] ToArray()
}

// ConsistencyRatio.cs - uses Saaty's Random Index
public readonly record struct ConsistencyRatio
{
    public double Value { get; }
    public bool IsAcceptable => Value <= 0.1;
    public static readonly double[] RandomIndex = { 0, 0, 0, 0.58, 0.90, 1.12, 1.24, 1.32, 1.41, 1.45, 1.49 };
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test src/AHP.Tests/AHP.Tests.csproj --filter "FullyQualifiedName~PairwiseComparisonMatrixTests"`
Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add src/AHP.Core tests/AHP.Core.Tests
git commit -m "feat(core): add domain models for AHP/ANP"
```

---

### Task 3: Mathematical Solver (AHP.Solver)

**Files:**
- Create: `src/AHP.Solver/Eigen/EigenvalueSolver.cs`
- Create: `src/AHP.Solver/Eigen/PowerIteration.cs`
- Create: `src/AHP.Solver/Eigen/EigenResult.cs`
- Create: `src/AHP.Solver/AHP/PriorityCalculator.cs`
- Create: `src/AHP.Solver/AHP/ConsistencyAnalyzer.cs`
- Create: `src/AHP.Solver/AHP/SensitivityAnalyzer.cs`
- Create: `src/AHP.Solver/ANP/SupermatrixBuilder.cs`
- Create: `src/AHP.Solver/ANP/SupermatrixConvergence.cs`
- Create: `src/AHP.Solver/ANP/NetworkPriorityCalculator.cs`
- Create: `src/AHP.Solver/Interfaces/IPriorityCalculator.cs`
- Create: `src/AHP.Solver/Interfaces/ISensitivityAnalyzer.cs`
- Create: `src/AHP.Solver/AHP.Solver.csproj` (update)

**Interfaces:**
- Consumes: Core domain models (PairwiseComparisonMatrix, ConsistencyRatio, PriorityVector)
- Produces: IPriorityCalculator, ISensitivityAnalyzer, INetworkPriorityCalculator

- [ ] **Step 1: Write failing tests for solver**

```csharp
// tests/AHP.Solver.Tests/Eigen/PowerIterationTests.cs
[Fact]
public void Compute_WithConsistent3x3_ReturnsCorrectEigenvector()
{
    var matrix = new double[,] { { 1, 3, 9 }, { 1/3.0, 1, 3 }, { 1/9.0, 1/3.0, 1 } };
    var result = PowerIteration.Compute(matrix, tolerance: 1e-10, maxIterations: 100);
    Assert.True(result.Converged);
    // Expected: [0.6923, 0.2308, 0.0769] approximately
    Assert.Equal(0.6923, result.Eigenvector[0], 3);
    Assert.Equal(0.2308, result.Eigenvector[1], 3);
    Assert.Equal(0.0769, result.Eigenvector[2], 3);
}

[Fact]
public void PriorityCalculator_Calculate_WithKnownMatrix_MatchesSaatyExample()
{
    // Saaty's car example: criteria weights
    var criteriaMatrix = new double[,] { { 1, 3, 5 }, { 1/3.0, 1, 2 }, { 1/5.0, 1/2.0, 1 } };
    var calc = new PriorityCalculator();
    var weights = calc.Calculate(criteriaMatrix);
    Assert.Equal(0.648, weights[0], 2);
    Assert.Equal(0.230, weights[1], 2);
    Assert.Equal(0.122, weights[2], 2);
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test src/AHP.Tests/AHP.Tests.csproj --filter "FullyQualifiedName~PowerIterationTests"`
Expected: FAIL

- [ ] **Step 3: Implement solver algorithms**

Key signatures:

```csharp
// PowerIteration.cs - principal eigenvector via power method
public static class PowerIteration
{
    public static EigenResult Compute(double[,] matrix, double tolerance = 1e-10, int maxIterations = 1000)
    {
        // Normalize matrix, iterate x_{k+1} = A * x_k / ||A * x_k||
        // Stop when ||x_{k+1} - x_k|| < tolerance
        // Return eigenvector (normalized to sum=1) and eigenvalue (Rayleigh quotient)
    }
}

public readonly record struct EigenResult
{
    public double[] Eigenvector { get; init; }
    public double Eigenvalue { get; init; }
    public bool Converged { get; init; }
    public int Iterations { get; init; }
}

// PriorityCalculator.cs - AHP priority vectors
public sealed class PriorityCalculator : IPriorityCalculator
{
    public PriorityVector Calculate(PairwiseComparisonMatrix matrix)
    {
        var array = matrix.ToArray();
        var result = PowerIteration.Compute(array);
        var consistency = matrix.CalculateConsistencyRatio();
        return new PriorityVector(result.Eigenvector, consistency, result.Converged);
    }
}

// ConsistencyAnalyzer.cs
public sealed class ConsistencyAnalyzer
{
    public ConsistencyRatio Analyze(PairwiseComparisonMatrix matrix)
    {
        var array = matrix.ToArray();
        var result = PowerIteration.Compute(array);
        var n = matrix.Size;
        var ci = (result.Eigenvalue - n) / (n - 1);
        var ri = ConsistencyRatio.RandomIndex[n > 10 ? 10 : n]; // Cap at 10
        return new ConsistencyRatio(ci / ri);
    }
}

// SensitivityAnalyzer.cs - one-at-a-time perturbation
public sealed class SensitivityAnalyzer : ISensitivityAnalyzer
{
    public SensitivityResult Analyze(HierarchicalModel model, ElementId targetElement, double perturbationRange = 0.1)
    {
        // Perturb each comparison involving targetElement by ±perturbationRange
        // Recompute priorities, track rank changes
        // Return ranked impacts
    }
}

// SupermatrixBuilder.cs - ANP supermatrix construction
public sealed class SupermatrixBuilder
{
    public double[,] BuildUnweightedSupermatrix(NetworkModel model)
    {
        // Column-stochastic supermatrix from all pairwise comparisons
    }
    public double[,] BuildWeightedSupermatrix(double[,] unweighted, double[] clusterWeights)
    {
        // Weight columns by cluster priorities
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test src/AHP.Tests/AHP.Tests.csproj --filter "FullyQualifiedName~Solver"`
Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add src/AHP.Solver tests/AHP.Solver.Tests
git commit -m "feat(solver): implement eigenvalue, priority, consistency, sensitivity, ANP supermatrix"
```

---

### Task 4: Application Layer Use Cases (AHP.Application)

**Files:**
- Create: `src/AHP.Application/UseCases/CreateModelUseCase.cs`
- Create: `src/AHP.Application/UseCases/UpdateComparisonUseCase.cs`
- Create: `src/AHP.Application/UseCases/CalculatePrioritiesUseCase.cs`
- Create: `src/AHP.Application/UseCases/RunSensitivityAnalysisUseCase.cs`
- Create: `src/AHP.Application/UseCases/ExportModelUseCase.cs`
- Create: `src/AHP.Application/UseCases/ImportModelUseCase.cs`
- Create: `src/AHP.Application/DTOs/ModelDto.cs`
- Create: `src/AHP.Application/DTOs/ComparisonDto.cs`
- Create: `src/AHP.Application/DTOs/PriorityResultDto.cs`
- Create: `src/AHP.Application/DTOs/ExportOptionsDto.cs`
- Create: `src/AHP.Application/Validators/ModelValidator.cs`
- Create: `src/AHP.Application/Validators/ComparisonValidator.cs`
- Create: `src/AHP.Application/Interfaces/IModelRepository.cs`
- Create: `src/AHP.Application/Interfaces/IExportService.cs`
- Create: `src/AHP.Application/Interfaces/IImportService.cs`
- Create: `src/AHP.Application/AHP.Application.csproj` (update)

**Interfaces:**
- Consumes: Core domain, Solver interfaces (IPriorityCalculator, ISensitivityAnalyzer)
- Produces: Use cases, DTOs, Validators, Repository/Service interfaces

- [ ] **Step 1: Write failing tests for use cases**

```csharp
// tests/AHP.Application.Tests/UseCases/CalculatePrioritiesUseCaseTests.cs
[Fact]
public async Task Execute_WithValidHierarchicalModel_ReturnsPrioritiesForAllLevels()
{
    var model = TestModelFactory.CreateCarExample();
    var useCase = new CalculatePrioritiesUseCase(
        Substitute.For<IPriorityCalculator>(),
        Substitute.For<IModelRepository>());
    
    var result = await useCase.Execute(model.Id);
    
    Assert.NotNull(result.CriteriaWeights);
    Assert.NotNull(result.AlternativeWeights);
    Assert.True(result.ConsistencyRatios.All(cr => cr.IsAcceptable || cr.Value < 0.2)); // Allow warning
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test --filter "CalculatePrioritiesUseCaseTests"`
Expected: FAIL

- [ ] **Step 3: Implement use cases**

Key signatures:

```csharp
// CalculatePrioritiesUseCase.cs
public sealed class CalculatePrioritiesUseCase
{
    private readonly IPriorityCalculator _calculator;
    private readonly IModelRepository _repository;
    
    public CalculatePrioritiesUseCase(IPriorityCalculator calculator, IModelRepository repository) { ... }
    
    public async Task<PriorityCalculationResult> Execute(ModelId modelId)
    {
        var model = await _repository.GetById(modelId);
        var validator = new ModelValidator();
        var validation = validator.Validate(model);
        if (!validation.IsValid) throw new ValidationException(validation.Errors);
        
        // Calculate based on model type
        return model switch
        {
            HierarchicalModel hm => CalculateHierarchical(hm),
            NetworkModel nm => CalculateNetwork(nm),
            _ => throw new NotSupportedException()
        };
    }
}

// ExportModelUseCase.cs
public sealed class ExportModelUseCase
{
    private readonly IExportService _exportService;
    private readonly IModelRepository _repository;
    
    public async Task<ExportResult> Execute(ModelId modelId, ExportOptions options)
    {
        var model = await _repository.GetById(modelId);
        return await _exportService.Export(model, options);
    }
}

// ModelValidator.cs - FluentValidation
public sealed class ModelValidator : AbstractValidator<IModel>
{
    public ModelValidator()
    {
        RuleFor(m => m.Goal).NotNull();
        RuleFor(m => m.Clusters).NotEmpty();
        RuleForEach(m => m.Clusters).SetValidator(new ClusterValidator());
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test --filter "Application"`
Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add src/AHP.Application tests/AHP.Application.Tests
git commit -m "feat(application): add use cases, DTOs, validators, service interfaces"
```

---

### Task 5: Infrastructure - Persistence and Export (AHP.Infrastructure)

**Files:**
- Create: `src/AHP.Infrastructure/Persistence/JsonModelRepository.cs`
- Create: `src/AHP.Infrastructure/Persistence/JsonModelSerializer.cs`
- Create: `src/AHP.Infrastructure/Persistence/ModelJsonContext.cs`
- Create: `src/AHP.Infrastructure/Export/QuestPdfExportService.cs`
- Create: `src/AHP.Infrastructure/Export/JsonExportService.cs`
- Create: `src/AHP.Infrastructure/Export/ReportTemplates/SummaryReport.cs`
- Create: `src/AHP.Infrastructure/Export/ReportTemplates/DetailedReport.cs`
- Create: `src/AHP.Infrastructure/Export/ReportTemplates/SensitivityReport.cs`
- Create: `src/AHP.Infrastructure/Localization/JsonLocalizationService.cs`
- Create: `src/AHP.Infrastructure/Localization/ResourceLocalizationService.cs`
- Create: `src/AHP.Infrastructure/Interfaces/IJsonSerializerOptions.cs`
- Create: `src/AHP.Infrastructure/AHP.Infrastructure.csproj` (add QuestPDF, System.Text.Json)

**Interfaces:**
- Consumes: Application interfaces (IModelRepository, IExportService, IImportService)
- Produces: JsonModelRepository, QuestPdfExportService, JsonExportService, localization services

- [ ] **Step 1: Write failing tests for infrastructure**

```csharp
// tests/AHP.Infrastructure.Tests/Persistence/JsonModelRepositoryTests.cs
[Fact]
public async Task SaveAndLoad_RoundTrip_PreservesAllData()
{
    var repo = new JsonModelRepository(new JsonModelSerializer(), "test_models");
    var model = TestModelFactory.CreateCarExample();
    
    await repo.Save(model);
    var loaded = await repo.GetById(model.Id);
    
    Assert.Equal(model.Goal.Name, loaded.Goal.Name);
    Assert.Equal(model.Clusters.Count, loaded.Clusters.Count);
    // Deep equality on comparisons
}

// tests/AHP.Infrastructure.Tests/Export/QuestPdfExportServiceTests.cs
[Fact]
public async Task Export_WithValidModel_CreatesPdfFile()
{
    var service = new QuestPdfExportService();
    var model = TestModelFactory.CreateCarExample();
    var result = await service.Export(model, new ExportOptions { Format = ExportFormat.Pdf, Template = ReportTemplate.Summary });
    
    Assert.True(File.Exists(result.FilePath));
    Assert.True(new FileInfo(result.FilePath).Length > 0);
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test --filter "Infrastructure"`
Expected: FAIL

- [ ] **Step 3: Implement infrastructure services**

Key signatures:

```csharp
// JsonModelRepository.cs
public sealed class JsonModelRepository : IModelRepository, IImportService
{
    private readonly JsonModelSerializer _serializer;
    private readonly string _storagePath;
    
    public async Task Save(IModel model)
    {
        var json = _serializer.Serialize(model);
        var path = Path.Combine(_storagePath, $"{model.Id}.json");
        await File.WriteAllTextAsync(path, json);
    }
    
    public async Task<IModel> GetById(ModelId id)
    {
        var path = Path.Combine(_storagePath, $"{id}.json");
        var json = await File.ReadAllTextAsync(path);
        return _serializer.Deserialize(json);
    }
}

// QuestPdfExportService.cs - QuestPDF fluent API
public sealed class QuestPdfExportService : IExportService
{
    public async Task<ExportResult> Export(IModel model, ExportOptions options)
    {
        var document = options.Template switch
        {
            ReportTemplate.Summary => new SummaryReport(model),
            ReportTemplate.Detailed => new DetailedReport(model),
            ReportTemplate.Sensitivity => new SensitivityReport(model),
            _ => throw new ArgumentOutOfRangeException()
        };
        
        var path = options.OutputPath ?? Path.GetTempFileName() + ".pdf";
        document.GeneratePdf(path);
        return new ExportResult(path, ExportFormat.Pdf);
    }
}

// JsonLocalizationService.cs - dynamic content localization
public sealed class JsonLocalizationService : ILocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _catalogs = new();
    
    public JsonLocalizationService(string localizationPath)
    {
        // Load all .json files from localizationPath/{lang}/*.json
    }
    
    public string GetString(string key, CultureInfo culture, params object[] args)
    {
        // Fallback chain: requested lang → en → key
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test --filter "Infrastructure"`
Expected: PASS

- [ ] **Step 5: Commit**

```bash
git add src/AHP.Infrastructure tests/AHP.Infrastructure.Tests
git commit -m "feat(infrastructure): add JSON persistence, QuestPDF export, hybrid localization"
```

---

### Task 6: Localization Resources (14 Languages)

**Files:**
- Create: `src/AHP.Presentation/Resources/Strings.resx` (English default)
- Create: `src/AHP.Presentation/Resources/Strings.de.resx`
- Create: `src/AHP.Presentation/Resources/Strings.es.resx`
- Create: `src/AHP.Presentation/Resources/Strings.fr.resx`
- Create: `src/AHP.Presentation/Resources/Strings.it.resx`
- Create: `src/AHP.Presentation/Resources/Strings.ja.resx`
- Create: `src/AHP.Presentation/Resources/Strings.ko.resx`
- Create: `src/AHP.Presentation/Resources/Strings.pl.resx`
- Create: `src/AHP.Presentation/Resources/Strings.pt-BR.resx`
- Create: `src/AHP.Presentation/Resources/Strings.ru.resx`
- Create: `src/AHP.Presentation/Resources/Strings.tr.resx`
- Create: `src/AHP.Presentation/Resources/Strings.zh-Hans.resx`
- Create: `src/AHP.Presentation/Resources/Strings.zh-Hant.resx`
- Create: `src/AHP.Presentation/Resources/Strings.cs.resx`
- Create: `src/AHP.Presentation/Resources/Strings.el.resx`
- Create: `src/AHP.Infrastructure/Localization/templates/` (14 JSON files for dynamic content)

**Interfaces:**
- Consumes: None (leaf task)
- Produces: Localized resources for UI and dynamic content

- [ ] **Step 1: Create base .resx with all UI keys**

```xml
<!-- Strings.resx - ~200 keys for UI -->
<data name="AppTitle" xml:space="preserve">
  <value>AHP Decision Analysis</value>
</data>
<data name="Menu_File_NewModel" xml:space="preserve">
  <value>New Model</value>
</data>
<data name="Matrix_ConsistencyRatio" xml:space="preserve">
  <value>Consistency Ratio: {0:P2}</value>
</data>
<!-- ... all UI strings -->
```

- [ ] **Step 2: Generate translated .resx files**

Use translation service or community contributions for 13 languages.
Minimum viable: English + German + Spanish + French + Japanese + Chinese (Simplified)

- [ ] **Step 3: Create JSON template files for dynamic content**

```json
// templates/model-templates.de.json
{
  "criteria": {
    "cost": "Kosten",
    "quality": "Qualität",
    "time": "Zeit"
  },
  "scales": {
    "saaty": "Saaty-Skala (1-9)"
  }
}
```

- [ ] **Step 4: Verify resource loading**

Run: `dotnet build`
Expected: PASS (resources compile)

- [ ] **Step 5: Commit**

```bash
git add src/AHP.Presentation/Resources src/AHP.Infrastructure/Localization/templates
git commit -m "feat(i18n): add 14-language resources (.resx + JSON templates)"
```

---

### Task 7: Presentation Layer - Avalonia UI (AHP.Presentation)

**Files:**
- Create: `src/AHP.Presentation/App.axaml`
- Create: `src/AHP.Presentation/App.axaml.cs`
- Create: `src/AHP.Presentation/MainWindow.axaml`
- Create: `src/AHP.Presentation/MainWindow.axaml.cs`
- Create: `src/AHP.Presentation/ViewModels/MainWindowViewModel.cs`
- Create: `src/AHP.Presentation/ViewModels/ModelWizardViewModel.cs`
- Create: `src/AHP.Presentation/ViewModels/MatrixEditorViewModel.cs`
- Create: `src/AHP.Presentation/ViewModels/ResultsViewModel.cs`
- Create: `src/AHP.Presentation/ViewModels/SensitivityViewModel.cs`
- Create: `src/AHP.Presentation/Views/ModelWizardView.axaml`
- Create: `src/AHP.Presentation/Views/MatrixEditorView.axaml`
- Create: `src/AHP.Presentation/Views/ResultsView.axaml`
- Create: `src/AHP.Presentation/Views/SensitivityView.axaml`
- Create: `src/AHP.Presentation/Converters/ComparisonValueConverter.cs`
- Create: `src/AHP.Presentation/Converters/ConsistencyColorConverter.cs`
- Create: `src/AHP.Presentation/Services/DialogService.cs`
- Create: `src/AHP.Presentation/Services/NavigationService.cs`
- Create: `src/AHP.Presentation/AHP.Presentation.csproj` (Avalonia, CommunityToolkit.Mvvm)

**Interfaces:**
- Consumes: Application use cases, Infrastructure services (export, localization)
- Produces: Complete runnable Avalonia application

- [ ] **Step 1: Write failing UI integration tests**

```csharp
// tests/AHP.Presentation.Tests/ViewModels/MatrixEditorViewModelTests.cs
[Fact]
public void SetComparison_ValidValue_UpdatesMatrixAndRecalculatesCR()
{
    var vm = new MatrixEditorViewModel(Substitute.For<IPriorityCalculator>(), 3);
    vm.SetComparison(0, 1, ComparisonValue.FromSaatyScale(3));
    
    Assert.Equal(3, vm.Matrix[0, 1].Value);
    Assert.Equal(1/3.0, vm.Matrix[1, 0].Value, 6); // Reciprocal auto-set
    Assert.NotNull(vm.ConsistencyRatio);
}
```

- [ ] **Step 2: Run tests to verify they fail**

Run: `dotnet test --filter "Presentation"`
Expected: FAIL

- [ ] **Step 3: Implement Avalonia UI with MVVM**

Key signatures:

```csharp
// MainWindowViewModel.cs
public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly ICreateModelUseCase _createModel;
    private readonly ICalculatePrioritiesUseCase _calculate;
    private readonly IExportModelUseCase _export;
    private readonly ILocalizationService _localization;
    
    [ObservableProperty] private IModel? _currentModel;
    [ObservableProperty] private PriorityCalculationResult? _results;
    [ObservableProperty] private string _statusMessage;
    
    [RelayCommand]
    private async Task NewModel() { /* Show wizard */ }
    
    [RelayCommand]
    private async Task Calculate() { /* Call use case, update results */ }
    
    [RelayCommand]
    private async Task Export(ExportFormat format) { /* Call export use case */ }
    
    [RelayCommand]
    private void ChangeLanguage(string cultureCode) 
    { 
        _localization.SetCulture(new CultureInfo(cultureCode));
        OnPropertyChanged(nameof(AppTitle)); // Trigger UI refresh
    }
}

// MatrixEditorView.axaml - DataGrid with Saaty scale dropdown
<DataGrid ItemsSource="{Binding MatrixRows}" AutoGenerateColumns="False">
    <DataGrid.Columns>
        <DataGridTemplateColumn Header=" ">
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <TextBlock Text="{Binding RowLabel}" VerticalAlignment="Center"/>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
        <!-- Dynamic columns for each comparison -->
    </DataGrid.Columns>
</DataGrid>

// ConsistencyColorConverter.cs - Green/Yellow/Red for CR
public class ConsistencyColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is ConsistencyRatio cr)
        {
            return cr.Value <= 0.1 ? Brushes.Green : cr.Value <= 0.2 ? Brushes.Orange : Brushes.Red;
        }
        return Brushes.Gray;
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

Run: `dotnet test --filter "Presentation"`
Expected: PASS

- [ ] **Step 5: Manual verification - run application**

Run: `dotnet run --project src/AHP.Presentation`
Expected: App launches, shows main window, can create model, enter comparisons, see CR, calculate, export

- [ ] **Step 6: Commit**

```bash
git add src/AHP.Presentation tests/AHP.Presentation.Tests
git commit -m "feat(presentation): Avalonia UI with wizard, matrix editor, results, export, 14-lang support"
```

---

### Task 8: End-to-End Integration Tests

**Files:**
- Create: `tests/AHP.Integration.Tests/FullWorkflowTests.cs`
- Create: `tests/AHP.Integration.Tests/ANPWorkflowTests.cs`
- Create: `tests/AHP.Integration.Tests/LocalizationTests.cs`
- Create: `tests/AHP.Integration.Tests/ExportTests.cs`

**Interfaces:**
- Consumes: All modules integrated
- Produces: Verified end-to-end workflows

- [ ] **Step 1: Write integration tests**

```csharp
// FullWorkflowTests.cs
[Fact]
public async Task CompleteAHPWorkflow_CarExample_MatchesSaatyResults()
{
    // 1. Create hierarchical model (Goal → Criteria → Alternatives)
    // 2. Enter all pairwise comparisons from Saaty's car example
    // 3. Calculate priorities
    // 4. Verify criteria weights match Saaty: [0.648, 0.230, 0.122]
    // 5. Verify alternative rankings match
    // 6. Export to JSON and PDF
    // 7. Import JSON and verify round-trip
}

[Fact]
public async Task ANPWorkflow_SimpleFeedbackLoop_Converges()
{
    // Create network model with feedback
    // Build supermatrix
    // Verify convergence within tolerance
    // Verify limit supermatrix columns sum to 1
}
```

- [ ] **Step 2: Run integration tests**

Run: `dotnet test tests/AHP.Integration.Tests`
Expected: PASS

- [ ] **Step 3: Commit**

```bash
git add tests/AHP.Integration.Tests
git commit -m "test(integration): add end-to-end workflow tests for AHP and ANP"
```

---

### Task 9: CI/CD Pipeline and Packaging

**Files:**
- Create: `.github/workflows/ci.yml`
- Create: `.github/workflows/release.yml`
- Create: `src/AHP.Presentation/Package.appxmanifest` (MSIX)
- Create: `packaging/` (scripts for .dmg, AppImage, Flatpak)

**Interfaces:**
- Consumes: Complete solution
- Produces: Automated build, test, package, release

- [ ] **Step 1: Create CI workflow**

```yaml
# .github/workflows/ci.yml
name: CI
on: [push, pull_request]
jobs:
  build-test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: '11.0.x' }
      - run: dotnet restore
      - run: dotnet build --no-restore --configuration Release
      - run: dotnet test --no-build --configuration Release --collect:"XPlat Code Coverage"
      - uses: codecov/codecov-action@v4
```

- [ ] **Step 2: Create release workflow with multi-platform packaging**

```yaml
# .github/workflows/release.yml
name: Release
on:
  push:
    tags: ['v*']
jobs:
  package:
    strategy:
      matrix:
        os: [ubuntu-latest, windows-latest, macos-latest]
    runs-on: ${{ matrix.os }}
    steps:
      - uses: actions/checkout@v4
      - run: dotnet publish src/AHP.Presentation -c Release -r ${{ matrix.os == 'ubuntu-latest' && 'linux-x64' || matrix.os == 'windows-latest' && 'win-x64' || 'osx-x64' }} --self-contained
      # Package: MSIX (Windows), .dmg (macOS), AppImage/Flatpak (Linux)
```

- [ ] **Step 3: Verify CI passes**

Push to GitHub, check Actions tab
Expected: All green

- [ ] **Step 4: Commit**

```bash
git add .github/workflows packaging
git commit -m "ci: add GitHub Actions CI/CD with multi-platform packaging"
```

---

### Task 10: Documentation and Final Polish

**Files:**
- Create: `README.md`
- Create: `docs/architecture.md`
- Create: `docs/user-guide.md`
- Create: `docs/developer-guide.md`
- Create: `CHANGELOG.md`
- Update: All XML documentation on public APIs (verify with docfx or similar)

**Interfaces:**
- Consumes: Complete implementation
- Produces: User and developer documentation

- [ ] **Step 1: Write README with badges, screenshots, quick start**

- [ ] **Step 2: Write architecture decision records (ADRs)**

- [ ] **Step 3: Verify XML documentation coverage**

Run: `dotnet build` (checks for missing XML docs due to TreatWarningsAsErrors)
Expected: PASS (no CS1591 warnings)

- [ ] **Step 4: Final full test run**

Run: `dotnet test --configuration Release`
Expected: All tests pass

- [ ] **Step 5: Commit**

```bash
git add README.md docs CHANGELOG.md
git commit -m "docs: add README, architecture, user/developer guides, changelog"
```

---

## Execution Recommendation

**Plan complete and saved to `docs/superpowers/plans/2026-12-18-ahp-implementation.md`.**

**Please review the plan. Which execution approach would you prefer?**

- **Subagent-driven** - A fresh subagent implements each task and a fresh reviewer checks it before the next one starts, then a whole-branch review at the end. Most thorough; costs a fresh context per task and per review.
- **Native** - I implement every task myself in this session, the way this harness runs work, then one fresh reviewer on the most capable model checks the whole branch. Cheapest and fastest; no independent review until the end.

**For this plan I recommend Native, because** the 10 tasks have strong sequential dependencies (each module builds on the previous), interfaces are explicitly defined in the plan, and a single context can maintain the architectural vision across all modules. The mathematical solver (Task 3) is the highest-risk component and benefits from focused attention rather than context switching.

**Does the plan capture what you want, and which approach should we use?**