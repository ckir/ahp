namespace AHP.Infrastructure.Export.ReportTemplates;

using AHP.Core.Interfaces;
using AHP.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

/// <summary>
/// Summary report template for AHP/ANP models.
/// </summary>
public sealed class SummaryReport : IDocument
{
    private readonly IModel _model;

    /// <summary>
    /// Initializes a new instance of the <see cref="SummaryReport"/> class.
    /// </summary>
    /// <param name="model">The model to generate a report for.</param>
    public SummaryReport(IModel model)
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
                column.Item().Text(_model.Goal).FontSize(14).FontColor(Colors.Grey.Darken1);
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
            // Model info
            column.Item().Element(ComposeModelInfo);
            column.Item().PaddingTop(20).Element(ComposeStructure);

            if (_model is HierarchicalModel hierarchicalModel)
            {
                column.Item().PaddingTop(20).Element(c => ComposeHierarchicalResults(c, hierarchicalModel));
            }
            else if (_model is NetworkModel networkModel)
            {
                column.Item().PaddingTop(20).Element(c => ComposeNetworkStructure(c, networkModel));
            }
        });
    }

    private void ComposeModelInfo(IContainer container)
    {
        container.Background(Colors.Grey.Lighten4).Padding(15).Column(column =>
        {
            column.Item().Text("Model Information").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().Text($"Description: {_model.Description ?? "N/A"}").FontSize(11);
            column.Item().Text($"Created: {_model.CreatedAt:yyyy-MM-dd HH:mm} UTC").FontSize(11);
            column.Item().Text($"Modified: {_model.ModifiedAt:yyyy-MM-dd HH:mm} UTC").FontSize(11);
            column.Item().Text($"Total Elements: {_model.GetAllElements().Count()}").FontSize(11);
        });
    }

    private void ComposeStructure(IContainer container)
    {
        container.Column(column =>
        {
            column.Item().Text("Model Structure").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().PaddingTop(10).Element(ComposeElementsTable);
        });
    }

    private void ComposeElementsTable(IContainer container)
    {
        var elements = _model.GetAllElements().ToList();
        
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(2); // Name
                columns.RelativeColumn(1); // Type
                columns.RelativeColumn(3); // Description
                columns.RelativeColumn(1); // Parent
            });

            table.Header(header =>
            {
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Name").FontColor(Colors.White).Bold();
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Type").FontColor(Colors.White).Bold();
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Description").FontColor(Colors.White).Bold();
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).Text("Parent").FontColor(Colors.White).Bold();
            });

            foreach (var element in elements)
            {
                var parentName = element switch
                {
                    Node n => _model.GetElement(n.ClusterId)?.Name ?? "N/A",
                    Alternative a => _model.GetElement(a.ClusterId)?.Name ?? "N/A",
                    _ => "N/A"
                };

                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(element.Name).FontSize(10);
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(element.GetType().Name).FontSize(10);
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(element.Description ?? "").FontSize(10);
                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(parentName).FontSize(10);
            }
        });
    }

    private void ComposeHierarchicalResults(IContainer container, HierarchicalModel model)
    {
        container.Column(column =>
        {
            column.Item().Text("AHP Results Summary").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            column.Item().PaddingTop(10).Text("Note: This summary report shows model structure only. For detailed priority calculations, use the Detailed report template.").FontSize(11).FontColor(Colors.Grey.Darken1);
            
            // Show criteria and alternatives
            if (model.CriteriaClusterId.HasValue)
            {
                var criteriaCluster = model.GetElement(model.CriteriaClusterId.Value) as Cluster;
                if (criteriaCluster != null)
                {
                    column.Item().PaddingTop(15).Text($"Criteria ({model.CriteriaIds.Count}):").FontSize(12).Bold();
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

            // Show comparison matrices status
            column.Item().PaddingTop(15).Text("Comparison Matrices:").FontSize(12).Bold();
            foreach (var kvp in model.ComparisonMatrices)
            {
                var parent = model.GetElement(kvp.Key);
                var status = kvp.Value.IsComplete ? "Complete" : $"Incomplete ({kvp.Value.Comparisons.Count}/{kvp.Value.Size * (kvp.Value.Size - 1) / 2})";
                column.Item().PaddingLeft(20).Text($"• {parent?.Name ?? kvp.Key.ToString()}: {status}").FontSize(10);
            }
        });
    }

    private void ComposeNetworkStructure(IContainer container, NetworkModel model)
    {
        container.Column(column =>
        {
            column.Item().Text("ANP Network Structure").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            
            column.Item().PaddingTop(10).Text($"Clusters ({model.ClusterOrder.Count}):").FontSize(12).Bold();
            foreach (var clusterId in model.ClusterOrder)
            {
                var cluster = model.GetElement(clusterId) as Cluster;
                if (cluster != null)
                {
                    column.Item().PaddingLeft(20).Text($"• {cluster.Name} ({cluster.NodeIds.Count} nodes)").FontSize(10);
                }
            }

            if (model.InnerDependencies.Any())
            {
                column.Item().PaddingTop(15).Text("Inner Dependencies:").FontSize(12).Bold();
                foreach (var kvp in model.InnerDependencies)
                {
                    var cluster = model.GetElement(kvp.Key) as Cluster;
                    column.Item().PaddingLeft(20).Text($"• {cluster?.Name ?? kvp.Key.ToString()}: {kvp.Value.Count} dependencies").FontSize(10);
                }
            }

            if (model.OuterDependencies.Any())
            {
                column.Item().PaddingTop(15).Text("Outer Dependencies:").FontSize(12).Bold();
                foreach (var kvp in model.OuterDependencies)
                {
                    var source = model.GetElement(kvp.Key) as Cluster;
                    var targets = kvp.Value.Select(t => model.GetElement(t) as Cluster).Where(c => c != null).Select(c => c!.Name).ToList();
                    column.Item().PaddingLeft(20).Text($"• {source?.Name ?? kvp.Key.ToString()} → {string.Join(", ", targets)}").FontSize(10);
                }
            }
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text($"AHP/ANP Decision Analysis - {_model.Name}").FontSize(8).FontColor(Colors.Grey.Darken1);
    }
}