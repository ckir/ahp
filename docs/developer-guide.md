# Developer Guide

## Prerequisites

- .NET 11 SDK
- IDE: Visual Studio 2022+, VS Code with C# Dev Kit, or JetBrains Rider
- Git

## Project Structure

```
src/
├── AHP.Core/           # Domain layer (no dependencies)
│   ├── Models/         # Model, Element, Cluster, Node, Alternative
│   ├── ValueObjects/   # ComparisonValue, Weight, ModelId, ElementId
│   ├── Interfaces/     # IModel, IElement
│   └── Exceptions/     # DomainExceptions
├── AHP.Solver/         # Mathematical algorithms
│   ├── Eigen/          # PowerIteration, EigenResult
│   ├── AHP/            # PriorityCalculator, ConsistencyAnalyzer, SensitivityAnalyzer
│   ├── ANP/            # SupermatrixBuilder, SupermatrixConvergence, NetworkPriorityCalculator
│   └── Interfaces/     # IPriorityCalculator, ISensitivityAnalyzer, INetworkPriorityCalculator
├── AHP.Application/    # Use cases & application services
│   ├── UseCases/       # CreateModel, CalculatePriorities, UpdateComparison, etc.
│   ├── DTOs/           # Data transfer objects
│   ├── Validators/     # FluentValidation validators
│   └── Interfaces/     # Repository & service abstractions
├── AHP.Infrastructure/ # External implementations
│   ├── Persistence/    # JsonModelRepository, JsonModelSerializer
│   ├── Export/         # JsonExportService, QuestPdfExportService, ReportTemplates
│   └── Localization/   # JsonLocalizationService, ResourceLocalizationService
├── AHP.Presentation/   # Avalonia UI
│   ├── ViewModels/     # MainWindow, ModelWizard, MatrixEditor, Results, Sensitivity
│   ├── Views/          # XAML views
│   ├── Converters/     # Value converters
│   ├── Services/       # DialogService, NavigationService
│   └── Program.cs      # DI configuration & entry point
tests/
├── AHP.Tests/          # Unit tests
└── AHP.Integration.Tests/ # End-to-end tests
```

## Building

```bash
# Debug build
dotnet build

# Release build
dotnet build --configuration Release

# Run tests
dotnet test

# Run specific test project
dotnet test src/AHP.Tests/AHP.Tests.csproj
dotnet test tests/AHP.Integration.Tests/AHP.Integration.Tests.csproj
```

## Running the Application

```bash
# Debug
dotnet run --project src/AHP.Presentation

# Release
dotnet run --project src/AHP.Presentation --configuration Release
```

## Adding a New Language

### 1. Static UI Strings (.resx)

1. Copy `src/AHP.Presentation/Resources/Strings.resx` to `Strings.<culture>.resx`
2. Translate all values
3. Add to project file:
   ```xml
   <EmbeddedResource Update="Resources/Strings.<culture>.resx">
     <Generator>ResXFileCodeGenerator</Generator>
     <LastGenOutput>Strings.<culture>.Designer.cs</LastGenOutput>
   </EmbeddedResource>
   ```
4. Register in `ResourceLocalizationService`

### 2. Dynamic Content (JSON)

1. Create `src/AHP.Infrastructure/Localization/templates/<culture>/ui.json`
2. Add translations for:
   - Model templates (criteria names, scale labels)
   - Report templates
   - Dynamic UI content

### 3. Verify

```bash
dotnet build
dotnet test --filter "Localization"
```

## Extending the Solver

### Adding a New Consistency Index

1. Implement in `ConsistencyAnalyzer`
2. Add tests in `ConsistencyAnalyzerTests.cs`
3. Validate against published literature

### Custom Eigenvalue Algorithm

1. Implement `IPriorityCalculator`
2. Register in DI (Program.cs)
3. Add integration tests

## Adding Export Formats

1. Implement `IExportService`
2. Create report template if PDF
3. Register in DI
4. Add to `ExportFormat` enum
5. Update UI (Export dialog)

## Testing

### Unit Test Pattern

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedResult()
{
    // Arrange
    var sut = new SystemUnderTest(dependencies);
    
    // Act
    var result = await sut.MethodName(input);
    
    // Assert
    result.Should().NotBeNull();
    result.Property.Should().Be(expected);
}
```

### Test Categories

- **Domain Tests**: Core models, value objects, matrices
- **Solver Tests**: Eigenvalue, consistency, sensitivity, ANP
- **Application Tests**: Use cases, validators, DTOs
- **Infrastructure Tests**: JSON serialization, PDF export, localization
- **Presentation Tests**: ViewModels, converters, commands
- **Integration Tests**: Full workflows, round-trips

### Running Specific Tests

```bash
# By namespace
dotnet test --filter "FullyQualifiedName~PairwiseComparisonMatrixTests"

# By category
dotnet test --filter "TestCategory=Solver"

# With coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Code Style

- **Nullable**: Enabled (`<Nullable>enable</Nullable>`)
- **Warnings as Errors**: Enabled (`<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`)
- **XML Docs**: Required on all public APIs (`<GenerateDocumentationFile>true</GenerateDocumentationFile>`)
- **Format**: `dotnet format` (enforced in CI)

### Conventions

- `record` for DTOs and value objects
- `sealed` classes by default
- `partial` ViewModels with `[ObservableProperty]`
- `[RelayCommand]` for commands
- Async suffix for async methods
- Constructor injection for DI

## Debugging

### Logging

Structured logging via Serilog:
```csharp
_logger.Information("Calculating priorities for model {ModelId}", modelId);
_logger.Warning("High consistency ratio: {CR}", cr.Value);
```

Log files: `logs/ahp-.txt` (daily rolling)

### Common Issues

| Issue | Solution |
|-------|----------|
| Build fails with CS1591 | Add XML docs to public members |
| Tests fail on CI only | Check for culture-dependent formatting |
| UI doesn't update | Check `[ObservableProperty]` and `OnPropertyChanged` |
| DI resolution fails | Verify service registration in Program.cs |

## Performance Profiling

```bash
# CPU profiling
dotnet trace collect --process-id <pid>

# Memory profiling
dotnet-counters monitor --process-id <pid>
```

## Contributing

1. Fork & clone
2. Create feature branch: `git switch -c feature/name`
3. Make changes with tests
4. Run full test suite: `dotnet test`
5. Format code: `dotnet format`
6. Submit PR

### Commit Messages

Follow Conventional Commits:
- `feat:` New feature
- `fix:` Bug fix
- `docs:` Documentation
- `test:` Tests
- `refactor:` Code restructuring
- `perf:` Performance improvement
- `chore:` Maintenance

## Release Process

1. Update version in `Directory.Build.props`
2. Update `CHANGELOG.md`
3. Create tag: `git tag v1.0.0`
4. Push tag: `git push origin v1.0.0`
5. GitHub Actions builds and creates release

## Useful Commands

```bash
# Clean everything
dotnet clean && rm -rf **/bin **/obj

# Restore with locked versions
dotnet restore --locked-mode

# Check for outdated packages
dotnet list package --outdated

# Generate documentation
dotnet docfx docs/docfx.json  # if configured
```