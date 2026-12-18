# AHP/ANP Decision Analysis

[![.NET](https://img.shields.io/badge/.NET-11.0-purple.svg)](https://dotnet.microsoft.com/)
[![Avalonia](https://img.shields.io/badge/Avalonia-11-blue.svg)](https://avaloniaui.net/)
[![QuestPDF](https://img.shields.io/badge/QuestPDF-Latest-green.svg)](https://www.questpdf.com/)
[![License](https://img.shields.io/badge/License-PolyForm%20Noncommercial%201.0.0-orange.svg)](LICENSE.txt)
[![Build](https://github.com/ckir/ahp/workflows/CI/badge.svg)](https://github.com/ckir/ahp/actions)

A cross-platform desktop application for **Analytic Hierarchy Process (AHP)** and **Analytic Network Process (ANP)** decision analysis.

## Features

- **AHP (Hierarchical)**: Structured decisions with goal → criteria → sub-criteria → alternatives
- **ANP (Network)**: Complex decisions with interdependencies and feedback loops
- **Pairwise Comparisons**: Intuitive matrix editor with Saaty's 1-9 scale
- **Consistency Analysis**: Real-time Consistency Ratio (CR) calculation with visual indicators
- **Priority Calculation**: Custom eigenvalue solver via power iteration (validated against Saaty's Random Index)
- **Sensitivity Analysis**: One-at-a-time perturbation analysis with rank change tracking
- **Multi-format Export**: JSON (full model + results) and PDF reports (Summary, Detailed, Sensitivity)
- **14 Languages**: English, German, Spanish, French, Italian, Japanese, Korean, Polish, Portuguese (BR), Russian, Turkish, Chinese (Simplified/Traditional), Greek
- **Cross-platform**: Windows, macOS, Linux (native Avalonia UI)

## Quick Start

### Prerequisites
- .NET 11 SDK or later

### Building from Source
```bash
git clone https://github.com/ckir/ahp.git
cd ahp
dotnet restore
dotnet build --configuration Release
```

### Running
```bash
dotnet run --project src/AHP.Presentation --configuration Release
```

### Creating Your First Model
1. Click **New Model** or press `Ctrl+N`
2. Choose **AHP (Hierarchical)** or **ANP (Network)**
3. Enter model name and decision goal
4. Define criteria and alternatives
5. Enter pairwise comparisons in the Matrix Editor
6. Click **Calculate** to compute priorities
7. View results in the Results tab
8. Export to JSON or PDF

## Screenshots

*Coming soon*

## Architecture

```
src/
├── AHP.Core          # Domain models, value objects, interfaces
├── AHP.Solver        # Mathematical algorithms (eigenvalue, consistency, sensitivity, ANP)
├── AHP.Application   # Use cases, DTOs, validators, service interfaces
├── AHP.Infrastructure # JSON persistence, QuestPDF export, localization
├── AHP.Presentation  # Avalonia UI (MVVM with CommunityToolkit.Mvvm)
└── AHP.Tests         # Unit tests
tests/
└── AHP.Integration.Tests # End-to-end integration tests
```

## Documentation

- [Architecture Guide](docs/architecture.md)
- [User Guide](docs/user-guide.md)
- [Developer Guide](docs/developer-guide.md)
- [Changelog](CHANGELOG.md)

## License

This project is licensed under the **PolyForm Noncommercial 1.0.0** license - see [LICENSE.txt](LICENSE.txt) for details.

> **Note**: This license permits free use for non-commercial purposes only. Commercial use requires a separate license.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Run tests: `dotnet test`
5. Submit a pull request

## Acknowledgments

- Based on **Thomas L. Saaty's** Analytic Hierarchy Process and Analytic Network Process
- Built with **Avalonia UI**, **QuestPDF**, **CommunityToolkit.Mvvm**
- Random Index values from Saaty's published tables