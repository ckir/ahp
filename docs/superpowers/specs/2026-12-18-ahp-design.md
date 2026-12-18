# AHP Desktop Application - Design Document

## Intent and Why

Build a multiplatform desktop application implementing the Analytic Hierarchy Process (AHP) and Analytic Network Process (ANP) by Thomas Saaty. The application enables structured decision-making through pairwise comparisons, consistency checking, and priority vector calculation, with results exportable to PDF and JSON.

**Why now:** No modern, open-source, multiplatform AHP/ANP tool exists with full localization support. Existing tools are either commercial, Windows-only, web-based, or abandoned.

## Goals

- **Core**: Implement AHP (hierarchical) and ANP (network) models with pairwise comparison matrices
- **Math**: Consistency Ratio (CR) calculation, eigenvalue/eigenvector priority extraction, sensitivity analysis
- **UX**: Guided model creation wizard, visual matrix editors, consistency feedback, results visualization
- **Export**: PDF reports (QuestPDF) and JSON (schema-versioned) for interoperability
- **Localization**: 14 languages (cs, de, es, fr, it, ja, ko, pl, pt-BR, ru, tr, zh-Hans, zh-Hant, el)
- **License**: PolyForm Noncommercial License 1.0.0
- **Documentation**: Full XML documentation on all public APIs, architecture decision records

## Non-Goals

- Cloud sync, collaboration, or multi-user features
- Web or mobile versions (desktop only)
- Other MCDM methods (TOPSIS, ELECTRE, PROMETHEE) - extensibility only
- Commercial licensing or marketplace distribution

## Anti-Goals

- Over-engineering for hypothetical future features
- Premature plugin architecture before core is solid
- Skipping mathematical correctness for UI polish

## Constraints

- .NET 11 (preview/LTS when available)
- Avalonia UI 11+ for cross-platform desktop
- PolyForm Noncommercial 1.0.0 - source available, non-commercial use only
- Must run on Windows, macOS, Linux without platform-specific code
- Mathematical accuracy validated against Saaty's published examples

## Approaches Considered

### 1. UI Framework: Avalonia UI ✅ Selected
- **Tradeoffs**: Mature XAML ecosystem, native rendering on all platforms, good MVVM support
- **Rejected**: MAUI (younger ecosystem, more churn), WPF (Windows-only), Electron (not .NET)

### 2. Architecture: Modular Monolith ✅ Selected
- **Structure**: `AHP.Core` (domain), `AHP.Solver` (math), `AHP.Application` (use cases), `AHP.Infrastructure` (persistence, export), `AHP.Presentation` (Avalonia UI)
- **Tradeoffs**: Clear boundaries, testable, allows future plugin extraction, simpler than microservices
- **Rejected**: Clean Architecture (more boilerplate), Vertical Slice (less explicit contracts)

### 3. Localization: Hybrid (.resx + JSON) ✅ Selected
- **Static UI**: `.resx` files per language (compile-time safety, tooling)
- **Dynamic content**: JSON per language for criteria/alternative names, model templates
- **Tradeoffs**: Best developer + translator experience, runtime language switching
- **Rejected**: Pure .resx (hard for dynamic content), Pure JSON (no compile-time UI checks)

### 4. PDF Generation: QuestPDF ✅ Selected
- **Tradeoffs**: Fluent layout API, free for non-commercial, excellent Avalonia integration, active development
- **Rejected**: PdfSharp (verbose), WeasyPrint (heavy Node dependency)

### 5. Math Library: Custom Implementation ✅ Selected
- **Tradeoffs**: Full control over numerical precision, Saaty-specific algorithms (CR, random index), no GPL dependency
- **Rejected**: Math.NET Numerics (GPL-incompatible for non-commercial), Accord.NET (abandoned)

## Architecture Decisions

### Module Structure
```
src/
├── AHP.Core/           # Domain entities, value objects, interfaces
├── AHP.Solver/         # Mathematical algorithms (eigenvalues, CR, ANP supermatrix)
├── AHP.Application/    # Use cases, DTOs, validators, orchestration
├── AHP.Infrastructure/ # Persistence (JSON), Export (PDF/JSON), Localization
├── AHP.Presentation/   # Avalonia UI, ViewModels, Views, Converters
└── AHP.Tests/          # Unit + integration tests
```

### Key Domain Models
- `Model` (abstract) → `HierarchicalModel` (AHP) / `NetworkModel` (ANP)
- `Cluster` / `Node` / `Element` - model structure
- `PairwiseComparisonMatrix` - comparisons with consistency tracking
- `PriorityVector` - computed weights with metadata
- `ConsistencyIndex` / `ConsistencyRatio` - validation

### Solver Pipeline
1. Build comparison matrices from user input
2. Validate completeness and reciprocity
3. Compute principal eigenvector (power iteration + normalization)
4. Calculate Consistency Index (CI) and Consistency Ratio (CR)
5. For ANP: Build supermatrix → weighted supermatrix → limit powers
6. Sensitivity analysis: perturb inputs, track rank changes

### Export Formats
- **JSON**: Schema-versioned, includes full model + computed results + metadata
- **PDF**: QuestPDF templates per report type (summary, detailed, sensitivity)

### Localization Files
```
Resources/
├── Strings.resx              # Default (en)
├── Strings.de.resx
├── Strings.ja.resx
... (14 total)
Localization/
├── templates/
│   ├── model-templates.de.json
│   └── ...
└── ui-strings/               # Dynamic UI content not in .resx
```

## What's Left to the Builder

- Exact Avalonia control templates and styling approach
- Specific test coverage targets (aim: 80%+ on Solver, 60% on Application)
- CI/CD pipeline configuration (GitHub Actions)
- Installer packaging (MSIX, .dmg, AppImage, Flatpak)
- Accessibility (screen readers, high contrast) - baseline compliance
- Performance benchmarks for large models (100+ elements)

## Approval

**Approved by**: User on 2026-12-18
**Next step**: Invoke writing-plans skill to create implementation plan