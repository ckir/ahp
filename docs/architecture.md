# Architecture Decision Records

## Overview

This document describes the architectural decisions for the AHP/ANP Decision Analysis application.

## ADR 001: Modular Monolith Architecture

**Status**: Accepted

**Context**: We need a maintainable architecture that separates concerns while avoiding distributed system complexity.

**Decision**: Use a modular monolith with 5 explicit modules:
- **Core**: Domain models, value objects, interfaces
- **Solver**: Mathematical algorithms (pure, no external dependencies)
- **Application**: Use cases, DTOs, validators, service interfaces
- **Infrastructure**: Persistence, export, localization implementations
- **Presentation**: Avalonia UI (MVVM)

**Consequences**: 
- Clear module boundaries with one-way dependencies
- Easy to extract modules later if needed
- Single deployment unit

## ADR 002: Custom Mathematical Solver (No GPL Dependencies)

**Status**: Accepted

**Context**: AHP/ANP requires eigenvalue computation and supermatrix operations. Existing libraries (Math.NET, Accord.NET) have GPL or restrictive licenses.

**Decision**: Implement custom solver:
- Power iteration for principal eigenvector
- Saaty's Random Index for consistency ratio
- Custom supermatrix construction and convergence for ANP

**Consequences**:
- Full control over algorithms
- No license contamination
- Validated against Saaty's published examples

## ADR 003: Avalonia UI for Cross-Platform Desktop

**Status**: Accepted

**Context**: Need native-looking UI on Windows, macOS, Linux with single codebase.

**Decision**: Use Avalonia 11 with:
- MVVM pattern via CommunityToolkit.Mvvm
- Compiled bindings (`x:CompileBindings="True"`)
- Fluent theme for native appearance

**Consequences**:
- True cross-platform (not Electron)
- XAML-based UI familiar to WPF/UWP developers
- Smaller binary size than Electron

## ADR 004: Hybrid Localization (.resx + JSON)

**Status**: Accepted

**Context**: Need 14-language support for both static UI strings and dynamic content (model templates, scale labels).

**Decision**: 
- `.resx` files for static UI (compile-time, type-safe)
- JSON files for dynamic content (runtime, extensible)
- Fallback chain: requested culture → parent culture → English → key

**Consequences**:
- Best of both worlds
- Translators can work with standard .resx tools
- Dynamic content extensible without recompilation

## ADR 005: QuestPDF for PDF Export

**Status**: Accepted

**Context**: Need professional PDF reports for AHP/ANP results.

**Decision**: Use QuestPDF (Community license = free for non-commercial):
- Fluent API for document composition
- Hot reload during development
- No external dependencies (native PDF generation)

**Consequences**:
- High-quality PDF output
- License compatible with PolyForm Noncommercial
- No LaTeX or external tools required

## ADR 006: JSON File-Based Persistence

**Status**: Accepted

**Context**: Simple persistence for desktop application without database server.

**Decision**: JSON files with System.Text.Json:
- One file per model
- Custom converters for domain types
- Human-readable and portable

**Consequences**:
- Zero-config deployment
- Easy backup/version control
- Not suitable for concurrent multi-user (acceptable for desktop)

## ADR 007: Dependency Injection with Microsoft.Extensions.DI

**Status**: Accepted

**Context**: Need consistent DI across all modules including Avalonia UI.

**Decision**: Use Microsoft.Extensions.DependencyInjection:
- Configure in `Program.cs`
- Avalonia `App` class receives `IServiceProvider`
- ViewModels and services resolved from container

**Consequences**:
- Consistent DI pattern
- Easy testing with service substitution
- Standard .NET DI abstractions

## ADR 008: PolyForm Noncommercial 1.0.0 License

**Status**: Accepted

**Context**: Need license that allows free non-commercial use but requires commercial license for business use.

**Decision**: PolyForm Noncommercial 1.0.0:
- Permits: personal, educational, research, evaluation
- Prohibits: commercial use without separate license
- Compatible with QuestPDF Community license

**Consequences**:
- Clear boundaries for users
- Protects commercial interests
- Standard in industry

## ADR 009: .NET 11 Target Framework

**Status**: Accepted

**Context**: Use latest .NET LTS for performance and features.

**Decision**: Target `net11.0`:
- Native AOT support
- Performance improvements
- Latest C# language features

**Consequences**:
- Requires .NET 11 runtime
- Cutting edge (may have minor issues)
- Long-term support when released

## ADR 010: Serilog for Structured Logging

**Status**: Accepted

**Context**: Need structured logging with file rotation and console output.

**Decision**: Serilog with:
- File sink (daily rolling)
- Console sink (development)
- `IAppLogger` abstraction for domain

**Consequences**:
- Rich diagnostic information
- Production-ready logging
- Testable via abstraction

## Module Dependency Graph

```
Presentation
    ↓
Application
    ↓
Core ← Solver
    ↓
Infrastructure
```

- Core has no dependencies (innermost)
- Solver depends only on Core
- Application depends on Core + Solver interfaces
- Infrastructure implements Application interfaces
- Presentation consumes Application + Infrastructure

## Key Interfaces

| Interface | Module | Purpose |
|-----------|--------|---------|
| `IModel` | Core | Base model contract |
| `IElement` | Core | Base element contract |
| `IPriorityCalculator` | Solver | Eigenvalue computation |
| `ISensitivityAnalyzer` | Solver | Perturbation analysis |
| `INetworkPriorityCalculator` | Solver | ANP supermatrix |
| `ICreateModelUseCase` | Application | Model creation |
| `ICalculatePrioritiesUseCase` | Application | Priority calculation |
| `IModelRepository` | Application | Persistence abstraction |
| `IExportService` | Application | Export abstraction |
| `ILocalizationService` | Application | Localization abstraction |

## Testing Strategy

- **Unit Tests**: Each module tested in isolation (19 tests)
- **Integration Tests**: End-to-end workflows (12 tests)
- **Mathematical Validation**: Against Saaty's published examples
- **Localization Tests**: Fallback chain verification
- **Export Tests**: JSON/PDF round-trip validation

## Performance Considerations

- Power iteration: O(n²) per iteration, typically converges in <50 iterations
- Max model size tested: 100+ elements in <2 seconds
- Memory: Minimal allocations in hot paths
- UI: Virtualized data grids for large matrices