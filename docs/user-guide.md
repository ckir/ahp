# User Guide

## Introduction

AHP/ANP Decision Analysis is a cross-platform desktop application for structured decision-making using the **Analytic Hierarchy Process (AHP)** and **Analytic Network Process (ANP)**.

## Getting Started

### Installation

Download the latest release for your platform:
- **Windows**: `.zip` or `.msix`
- **macOS**: `.dmg` or `.tar.gz`
- **Linux**: `.tar.gz` or `.AppImage`

Or build from source:
```bash
git clone https://github.com/ckir/ahp.git
cd ahp
dotnet run --project src/AHP.Presentation --configuration Release
```

### First Launch

On first launch, you'll see the main window with:
- **Menu bar**: File, Edit, View, Help
- **Toolbar**: Quick actions (New, Open, Save, Calculate, Export)
- **Navigation pane**: Model Wizard, Matrix Editor, Results, Sensitivity
- **Content area**: Active view
- **Status bar**: Current model info and messages

## Creating a Model

### Model Wizard (Recommended for Beginners)

1. Click **Model Wizard** in navigation or `File → New Model` (`Ctrl+N`)
2. **Step 1: Model Type**
   - **AHP (Hierarchical)**: Goal → Criteria → Alternatives (no feedback)
   - **ANP (Network)**: Clusters with interdependencies and feedback loops
3. **Step 2: Basic Information**
   - Model name
   - Decision goal
   - Optional description
4. **Step 3: Structure**
   - For AHP: Number of criteria, sub-criteria per criterion, alternatives
   - For ANP: Number of clusters
5. Click **Create**

The wizard creates a model structure with empty comparison matrices.

### Manual Model Creation (Advanced)

For full control, create elements manually in the Matrix Editor after creating a basic model.

## Pairwise Comparisons

### Matrix Editor

The Matrix Editor is where you enter pairwise comparisons:

1. Select **Matrix Editor** in navigation
2. Choose a matrix from the dropdown (criteria, alternatives under each criterion)
3. Enter comparisons using the **Saaty 1-9 Scale**:
   - **1**: Equal importance
   - **3**: Moderate importance
   - **5**: Strong importance
   - **7**: Very strong importance
   - **9**: Extreme importance
   - **2, 4, 6, 8**: Intermediate values
   - Reciprocals are auto-filled (if A=3×B, then B=1/3×A)

### Consistency Ratio (CR)

- **CR ≤ 0.10**: ✅ Acceptable (green)
- **0.10 < CR ≤ 0.20**: ⚠️ Warning (orange) - review comparisons
- **CR > 0.20**: ❌ High inconsistency (red) - revise comparisons

The CR updates in real-time as you enter values.

### Incomplete Matrices

You can leave comparisons blank. The system:
- Shows completeness percentage
- Calculates CR only when matrix is complete
- Allows saving/calculating with partial data

## Calculating Priorities

1. Ensure all required matrices have comparisons
2. Click **Calculate** in toolbar or press `F5`
3. View results in **Results** tab

### Results View

**Criteria Weights**: Relative importance of each criterion
**Alternative Rankings**: Global priorities for each alternative
**Consistency Details**: CR for each matrix with status

## Sensitivity Analysis

Test how robust your decision is to changes in judgments:

1. Select **Sensitivity Analysis** in navigation
2. Choose an element to perturb (criteria or alternative)
3. Set perturbation range (default 10%)
4. Click **Run Analysis**

Results show:
- Weight changes for each comparison
- Rank changes (if any)
- Visual indicators for significant shifts

## Exporting Results

### JSON Export
- Full model data + calculated results
- Portable, human-readable
- Can be imported back into the application

### PDF Reports
Three templates:
- **Summary**: Key results, weights, rankings
- **Detailed**: All matrices, calculations, consistency
- **Sensitivity**: Perturbation analysis results

## Language Support

Change language via `View → Language` (14 languages):
- English, German, Spanish, French, Italian
- Japanese, Korean, Polish, Portuguese (Brazil)
- Russian, Turkish, Chinese (Simplified/Traditional), Greek

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| New Model | `Ctrl+N` |
| Open Model | `Ctrl+O` |
| Save Model | `Ctrl+S` |
| Calculate | `F5` |
| Export | `Ctrl+E` |
| Exit | `Alt+F4` |
| Undo | `Ctrl+Z` |
| Redo | `Ctrl+Y` |

## Troubleshooting

### "Calculation did not converge"
- Check for highly inconsistent matrices (CR > 0.2)
- Simplify model structure
- For ANP: check for circular dependencies

### "Matrix incomplete"
- Fill all pairwise comparisons
- Or accept partial results with warning

### Application won't start
- Ensure .NET 11 runtime is installed
- Check logs in `%APPDATA%/AHP/logs` (Windows) or `~/.local/share/AHP/logs` (Linux/macOS)

## Tips for Better Decisions

1. **Keep it simple**: Start with 3-5 criteria, 3-5 alternatives
2. **Use consistent scale**: Don't mix "slightly better" with "much better"
3. **Review CR**: Aim for CR < 0.10
4. **Run sensitivity**: Check if small changes flip rankings
5. **Document assumptions**: Use description fields
6. **Iterate**: Refine comparisons based on results

## References

- Saaty, T.L. (1980). *The Analytic Hierarchy Process*. McGraw-Hill.
- Saaty, T.L. (1996). *Decision Making with Dependence and Feedback*. RWS Publications.
- Saaty, T.L. & Vargas, L.G. (2006). *Decision Making with the Analytic Network Process*. Springer.