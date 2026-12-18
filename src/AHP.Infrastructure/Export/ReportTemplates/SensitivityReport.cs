namespace AHP.Infrastructure.Export.ReportTemplates;

using AHP.Core.Interfaces;
using AHP.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

/// <summary>
/// Sensitivity analysis report template for AHP models.
/// </summary>
public sealed class SensitivityReport : IDocument
{
    private readonly IModel _model;

    /// <summary>
    /// Initializes a new instance of the <see cref="SensitivityReport"/> class.
    /// </summary>
    /// <param name="model">The model to generate a report for.</param>
    public SensitivityReport(IModel model)
    {
        _model = model;
    }

    /// <inheritdoc/>
    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    /// <inheritdoc/>
    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(50);
            page.Header().Element(ComposeHeader);
            page.Content().Element(ComposeContent);
            page.Footer().Element(ComposeFooter);
        });
    }

    private void ComposeHeader(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text(_model.Name).FontSize(24).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().Text("Sensitivity Analysis Report").FontSize(14).FontColor(Colors.Grey.Darken1);
            });

            row.ConstantItem(100).AlignRight().Column(column =>
            {
                column.Item().Text($"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC").FontSize(10).FontColor(Colors.Grey.Darken1);
                column.Item().Text($"Model ID: {_model.Id.Value:N}").FontSize(10).FontColor(Colors.Grey.Darken1);
            });
        });
    }

    private void ComposeContent(IContainer container)
    {
        container.PaddingVertical(20).Column(column =>
        {
            column.Item().Element(ComposeModelInfo);
            column.Item().PaddingTop(20).Element(ComposeSensitivityInfo);
            
            if (_model is HierarchicalModel)
            {
                column.Item().PaddingTop(20).Element(ComposeHierarchicalSensitivity);
            }
            else
            {
                column.Item().PaddingTop(20).Text("Sensitivity analysis is only available for hierarchical (AHP) models.").FontSize(12).FontColor(Colors.Grey.Darken1);
            }
        });
    }

    private void ComposeModelInfo(IContainer container)
    {
        container.Background(Colors.Grey.Lighten4).Padding(15).Column(column =>
        {
            column.Item().Text("Model Information").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().Text($"Description: {_model.Description ?? "N/A"}").FontSize(11);
            column.Item().Text($"Goal: {_model.Goal}").FontSize(11);
            column.Item().Text($"Created: {_model.CreatedAt:yyyy-MM-dd HH:mm} UTC").FontSize(11);
            column.Item().Text($"Model Type: {_model.GetType().Name}").FontSize(11);
        });
    }

    private void ComposeSensitivityInfo(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Text("About Sensitivity Analysis").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().PaddingTop(10).Text(
                "Sensitivity analysis examines how changes in pairwise comparison judgments affect the final priorities. " +
                "It helps identify which comparisons have the most influence on the decision outcome.").FontSize(11);
            column.Item().PaddingTop(10).Text(
                "The analysis perturbs each comparison by a specified range (e.g., ±10%) and observes " +
                "the resulting changes in alternative rankings and weights.").FontSize(11);
            column.Item().PaddingTop(10).Text(
                "Key metrics:").FontSize(11).Bold();
            column.Item().PaddingLeft(20).Text("• Weight Change: Absolute change in priority weight").FontSize(10);
            column.Item().PaddingLeft(20).Text("• Rank Change: Change in alternative ranking (positive = improved)").FontSize(10);
            column.Item().PaddingLeft(20).Text("• Critical Comparisons: Those causing rank reversal or large weight shifts").FontSize(10);
        });
    }

    private void ComposeHierarchicalSensitivity(IContainer container)
    {
        var model = (HierarchicalModel)_model;
        
        container.Column(column =>
        {
            column.Item().Text("Sensitivity Analysis Structure").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            
            // Show criteria and alternatives available for analysis
            if (model.CriteriaClusterId.HasValue)
            {
                var criteriaCluster = model.GetElement(model.CriteriaClusterId.Value) as Cluster;
                if (criteriaCluster != null)
                {
                    column.Item().PaddingTop(15).Text($"Criteria for Goal Comparison ({model.CriteriaIds.Count}):").FontSize(12).Bold();
                    foreach (var criteriaId in model.CriteriaIds)
                    {
                        var criteria = model.GetElement(criteriaId) as Node;
                        if (criteria != null)
                        {
                            column.Item().PaddingLeft(20).Text($"• {criteria.Name}").FontSize(10);
                        }
                    }
                }
            }

            if (model.AlternativesClusterId.HasValue)
            {
                var altCluster = model.GetElement(model.AlternativesClusterId.Value) as Cluster;
                if (altCluster != null)
                {
                    column.Item().PaddingTop(15).Text($"Alternatives ({model.AlternativeIds.Count}):").FontSize(12).Bold();
                    foreach (var altId in model.AlternativeIds)
                    {
                        var alt = model.GetElement(altId) as Alternative;
                        if (alt != null)
                        {
                            column.Item().PaddingLeft(20).Text($"• {alt.Name}").FontSize(10);
                        }
                    }
                }
            }

            // Show matrices available for sensitivity analysis
            column.Item().PaddingTop(20).Text("Comparison Matrices Available for Analysis:").FontSize(12).Bold();
            foreach (var kvp in model.ComparisonMatrices)
            {
                var parent = model.GetElement(kvp.Key);
                var comparisonCount = kvp.Value.Comparisons.Count;
                var totalComparisons = kvp.Value.Size * (kvp.Value.Size - 1) / 2;
                var status = comparisonCount == totalComparisons ? "Complete" : $"Partial ({comparisonCount}/{totalComparisons})";
                
                column.Item().PaddingLeft(20).Text($"• {parent?.Name ?? kvp.Key.ToString()}: {status}").FontSize(10);
            }

            // Instructions
            column.Item().PageBreak();
            column.Item().PaddingTop(20).Text("Running Sensitivity Analysis").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().PaddingTop(10).Text(
                "To perform sensitivity analysis on this model:").FontSize(11).Bold();
            column.Item().PaddingTop(10).PaddingLeft(20).Text("1. Select the target element (criterion or alternative) to analyze").FontSize(10);
            column.Item().PaddingLeft(20).Text("2. Choose the perturbation range (default: ±10%)").FontSize(10);
            column.Item().PaddingLeft(20).Text("3. Run the analysis through the application's sensitivity analysis feature").FontSize(10);
            column.Item().PaddingLeft(20).Text("4. Review results showing weight and rank changes for each comparison").FontSize(10);
            
            column.Item().PaddingTop(20).Text(
                "Interpretation Guidelines:").FontSize(11).Bold();
            column.Item().PaddingLeft(20).Text("• Comparisons with large weight changes are critical to the decision").FontSize(10);
            column.Item().PaddingLeft(20).Text("• Rank changes indicate potential rank reversal risk").FontSize(10);
            column.Item().PaddingLeft(20).Text("• If small perturbations cause rank reversal, gather more precise judgments").FontSize(10);
            column.Item().PaddingLeft(20).Text("• Focus verification efforts on the most sensitive comparisons").FontSize(10);
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text($"AHP/ANP Decision Analysis - {_model.Name} - Sensitivity Report").FontSize(8).FontColor(Colors.Grey.Darken1);
    }
}