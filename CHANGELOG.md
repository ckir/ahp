# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.1] - 2026-12-18

### Added
- Linux AppImage in release packages

### Fixed
- CI and release workflows failing on `setup-dotnet` cache without a lock file

## [1.0.0] - 2026-12-18

### Added
- **Core Domain Models** (Task 2)
  - `ComparisonValue`, `Weight`, `ModelId`, `ElementId` value objects
  - `Comparison`, `PairwiseComparisonMatrix` with consistency ratio calculation
  - `PriorityVector` for eigenvalue results
  - `Model`, `Element`, `Cluster`, `Node`, `Alternative` base classes
  - `HierarchicalModel` (AHP) and `NetworkModel` (ANP)
  - Domain exceptions: `InconsistentMatrixException`, `InvalidComparisonException`, etc.

- **Mathematical Solver** (Task 3)
  - `PowerIteration` eigenvalue solver with convergence criteria
  - `ConsistencyAnalyzer` with Saaty's Random Index (n=1..15)
  - `PriorityCalculator` for AHP priority vectors
  - `SensitivityAnalyzer` for one-at-a-time perturbation analysis
  - `SupermatrixBuilder` for ANP supermatrix construction
  - `SupermatrixConvergence` for limit supermatrix computation
  - `NetworkPriorityCalculator` for ANP priority calculation

- **Application Layer Use Cases** (Task 4)
  - `CreateModelUseCase` for AHP/ANP model creation
  - `CalculatePrioritiesUseCase` for priority computation
  - `UpdateComparisonUseCase` for modifying pairwise comparisons
  - `RunSensitivityAnalysisUseCase` for sensitivity analysis
  - `ExportModelUseCase` / `ImportModelUseCase` for data exchange
  - DTOs: `CreateModelDto`, `PriorityResultDto`, `SensitivityResultDto`, `ExportOptions`
  - FluentValidation validators for all DTOs
  - Service interfaces: `IModelRepository`, `IExportService`, `IImportService`, `ILocalizationService`

- **Infrastructure** (Task 5)
  - `JsonModelRepository` with JSON file persistence
  - `JsonModelSerializer` with custom converters for domain types
  - `QuestPdfExportService` for PDF reports (Summary, Detailed, Sensitivity)
  - `JsonExportService` for JSON export
  - `JsonLocalizationService` for dynamic content
  - `ResourceLocalizationService` for static UI strings (.resx)
  - Report templates for all export formats

- **Localization** (Task 6)
  - 14 languages: English, Czech, German, Spanish, French, Italian, Japanese, Korean, Polish, Portuguese (BR), Russian, Turkish, Chinese (Simplified/Traditional), Greek
  - `.resx` files for static UI (compile-time, type-safe)
  - JSON template files for dynamic content (runtime, extensible)

- **Presentation Layer - Avalonia UI** (Task 7)
  - `MainWindowViewModel` with navigation, model management, commands
  - `ModelWizardViewModel` for guided model creation
  - `MatrixEditorViewModel` for pairwise comparison entry
  - `ResultsViewModel` for displaying priorities and consistency
  - `SensitivityViewModel` for sensitivity analysis
  - 10 value converters (BooleanToVisibility, ConsistencyRatioToColor, etc.)
  - `DialogService`, `NavigationService`
  - 4 XAML views with compiled bindings
  - DI configuration in `Program.cs` with `Microsoft.Extensions.DI`

- **Integration Tests** (Task 8)
  - 12 end-to-end integration tests covering:
    - Complete AHP workflow (Saaty car example)
    - ANP workflow with feedback loops
    - JSON/PDF export and import round-trips
    - Localization fallback chains
    - Multi-language string retrieval

- **CI/CD Pipeline** (Task 9)
  - GitHub Actions CI workflow (build, test, format check, docs check)
  - GitHub Actions Release workflow (multi-platform packaging)
  - Packaging scripts for Linux (AppImage, tar.gz), Windows (ZIP, MSIX), macOS (DMG, tar.gz)

- **Documentation** (Task 10)
  - `README.md` with quick start and architecture overview
  - `docs/architecture.md` with ADRs and dependency graph
  - `docs/user-guide.md` with step-by-step usage instructions
  - `docs/developer-guide.md` for contributors
  - `CHANGELOG.md` (this file)

### Technical Details
- **Target Framework**: .NET 11 (`net11.0`)
- **UI Framework**: Avalonia 11 with Fluent theme
- **PDF Generation**: QuestPDF (Community license)
- **MVVM**: CommunityToolkit.Mvvm 8.2
- **Validation**: FluentValidation 11.9
- **Logging**: Serilog with file (daily rolling) and console sinks
- **License**: PolyForm Noncommercial 1.0.0
- **Test Coverage**: 31 tests (19 unit + 12 integration), all passing

### Architecture
Modular monolith with 5 modules:
```
Presentation
    ↓
Application
    ↓
Core ← Solver
    ↓
Infrastructure
```

### Validation
- Mathematical algorithms validated against Saaty's published examples
- Consistency Ratio uses official Random Index values
- Eigenvalue solver converges within 1e-10 tolerance
- ANP supermatrix convergence tested with feedback loops

### Known Limitations
- JSON persistence is file-based (not suitable for concurrent multi-user)
- ANP convergence not guaranteed for all network structures
- PDF export requires QuestPDF Community license (non-commercial only)
- No cloud synchronization or collaboration features