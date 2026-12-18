namespace AHP.Infrastructure.Export.ReportTemplates;

using AHP.Core.Interfaces;
using AHP.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

/// <summary>
/// Detailed report template for AHP/ANP models with full matrices and calculations.
/// </summary>
public sealed class DetailedReport : IDocument
{
    private readonly IModel _model;

    /// <summary>
    /// Initializes a new instance of the <see cref="DetailedReport"/> class.
    /// </summary>
    /// <param name="model">The model to generate a report for.</param>
    public DetailedReport(IModel model)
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
            column.Item().Element(ComposeModelInfo);
            column.Item().PaddingTop(20).Element(ComposeStructure);
            
            if (_model is HierarchicalModel hierarchicalModel)
            {
                column.Item().PaddingTop(20).PageBreak();
                column.Item().Element(c => ComposeHierarchicalDetails(c, hierarchicalModel));
            }
            else if (_model is NetworkModel networkModel)
            {
                column.Item().PaddingTop(20).PageBreak();
                column.Item().Element(c => ComposeNetworkDetails(c, networkModel));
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
            column.Item().Text($"Model Type: {_model.GetType().Name}").FontSize(11);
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
                columns.RelativeColumn(2);
                columns.RelativeColumn(1);
                columns.RelativeColumn(3);
                columns.RelativeColumn(1);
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

    private void ComposeHierarchicalDetails(IContainer container, HierarchicalModel model)
    {
        container.Column(column =>
        {
            column.Item().Text("Hierarchical Model Details").FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
            
            // Criteria
            if (model.CriteriaClusterId.HasValue)
            {
                var criteriaCluster = model.GetElement(model.CriteriaClusterId.Value) as Cluster;
                if (criteriaCluster != null)
                {
                    column.Item().PaddingTop(15).Text($"Criteria Cluster: {criteriaCluster.Name}").FontSize(14).Bold();
                    column.Item().PaddingTop(10).Text("Criteria:").FontSize(12).Bold();
                    
                    foreach (var criteriaId in model.CriteriaIds)
                    {
                        var criteria = model.GetElement(criteriaId) as Node;
                        if (criteria != null)
                        {
                            column.Item().PaddingLeft(20).Text($"• {criteria.Name}: {criteria.Description ?? "N/A"}").FontSize(10);
                        }
                    }

                    // Goal -> Criteria matrix
                    if (model.ComparisonMatrices.TryGetValue(model.CriteriaClusterId.Value, out var goalMatrix))
                    {
                        column.Item().PaddingTop(15).Text("Goal → Criteria Comparison Matrix:").FontSize(12).Bold();
                        column.Item().PaddingTop(10).Element(c => ComposeMatrixTable(c, goalMatrix, model.CriteriaIds.Select(id => model.GetElement(id) as Node).Where(n => n != null).Select(n => n!.Name).ToList()));
                    }
                }
            }

            // Alternatives
            if (model.AlternativesClusterId.HasValue)
            {
                var altCluster = model.GetElement(model.AlternativesClusterId.Value) as Cluster;
                if (altCluster != null)
                {
                    column.Item().PaddingTop(15).Text($"Alternatives Cluster: {altCluster.Name}").FontSize(14).Bold();
                    column.Item().PaddingTop(10).Text("Alternatives:").FontSize(12).Bold();
                    
                    foreach (var altId in model.AlternativeIds)
                    {
                        var alt = model.GetElement(altId) as Alternative;
                        if (alt != null)
                        {
                            column.Item().PaddingLeft(20).Text($"• {alt.Name}: {alt.Description ?? "N/A"}").FontSize(10);
                        }
                    }

                    // Criteria -> Alternatives matrices
                    foreach (var criteriaId in model.CriteriaIds)
                    {
                        if (model.ComparisonMatrices.TryGetValue(criteriaId, out var altMatrix))
                        {
                            var criteria = model.GetElement(criteriaId) as Node;
                            column.Item().PageBreak();
                            column.Item().Text($"{criteria?.Name ?? "Criteria"} → Alternatives Comparison Matrix:").FontSize(12).Bold();
                            column.Item().PaddingTop(10).Element(c => ComposeMatrixTable(c, altMatrix, model.AlternativeIds.Select(id => model.GetElement(id) as Alternative).Where(a => a != null).Select(a => a!.Name).ToList()));
                        }
                    }
                }
            }

            // Validation results
            column.Item().PageBreak();
            column.Item().PaddingTop(20).Text("Validation Results").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            var errors = model.Validate();
            if (errors.Count == 0)
            {
                column.Item().PaddingTop(10).Background(Colors.Green.Lighten4).Padding(10).Text("✓ Model is valid - no errors found").FontColor(Colors.Green.Darken2).Bold();
            }
            else
            {
                column.Item().PaddingTop(10).Background(Colors.Red.Lighten4).Padding(10).Column(col =>
                {
                    col.Item().Text("✗ Validation Errors:").FontColor(Colors.Red.Darken2).Bold();
                    foreach (var error in errors)
                    {
                        col.Item().PaddingLeft(20).Text($"• {error}").FontColor(Colors.Red.Darken2).FontSize(10);
                    }
                });
            }
        });
    }

    private void ComposeNetworkDetails(IContainer container, NetworkModel model)
    {
        container.Column(column =>
        {
            column.Item().Text("Network Model Details").FontSize(18).Bold().FontColor(Colors.Blue.Darken2);
            
            // Clusters
            column.Item().PaddingTop(15).Text($"Clusters ({model.ClusterOrder.Count}):").FontSize(14).Bold();
            foreach (var clusterId in model.ClusterOrder)
            {
                var cluster = model.GetElement(clusterId) as Cluster;
                if (cluster != null)
                {
                    column.Item().PaddingLeft(20).Text($"• {cluster.Name} ({cluster.NodeIds.Count} nodes)").FontSize(10);
                    
                    foreach (var nodeId in cluster.NodeIds)
                    {
                        var node = model.GetElement(nodeId) as Node;
                        if (node != null)
                        {
                            column.Item().PaddingLeft(40).Text($"◦ {node.Name}: {node.Description ?? "N/A"}").FontSize(9);
                        }
                    }
                }
            }

            // Inner dependencies
            if (model.InnerDependencies.Any())
            {
                column.Item().PaddingTop(15).Text("Inner Dependencies (within clusters):").FontSize(12).Bold();
                foreach (var kvp in model.InnerDependencies)
                {
                    var cluster = model.GetElement(kvp.Key) as Cluster;
                    column.Item().PaddingLeft(20).Text($"{cluster?.Name ?? kvp.Key.ToString()}: {kvp.Value.Count} inner dependencies").FontSize(10);
                }
            }

            // Outer dependencies
            if (model.OuterDependencies.Any())
            {
                column.Item().PaddingTop(15).Text("Outer Dependencies (between clusters):").FontSize(12).Bold();
                foreach (var kvp in model.OuterDependencies)
                {
                    var source = model.GetElement(kvp.Key) as Cluster;
                    var targets = kvp.Value.Select(t => model.GetElement(t) as Cluster).Where(c => c != null).Select(c => c!.Name).ToList();
                    column.Item().PaddingLeft(20).Text($"{source?.Name ?? kvp.Key.ToString()} → {string.Join(", ", targets)}").FontSize(10);
                }
            }

            // Comparison matrices
            if (model.ComparisonMatrices.Any())
            {
                column.Item().PageBreak();
                column.Item().PaddingTop(20).Text("Comparison Matrices").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
                
                foreach (var kvp in model.ComparisonMatrices)
                {
                    var cluster = model.GetElement(kvp.Key) as Cluster;
                    column.Item().PaddingTop(15).Text($"Cluster: {cluster?.Name ?? kvp.Key.ToString()}").FontSize(12).Bold();
                    column.Item().PaddingTop(10).Element(c => ComposeMatrixTable(c, kvp.Value, new()));
                }
            }

            // Validation results
            column.Item().PageBreak();
            column.Item().PaddingTop(20).Text("Validation Results").FontSize(16).Bold().FontColor(Colors.Blue.Darken2);
            var errors = model.Validate();
            if (errors.Count == 0)
            {
                column.Item().PaddingTop(10).Background(Colors.Green.Lighten4).Padding(10).Text("✓ Model is valid - no errors found").FontColor(Colors.Green.Darken2).Bold();
            }
            else
            {
                column.Item().PaddingTop(10).Background(Colors.Red.Lighten4).Padding(10).Column(col =>
                {
                    col.Item().Text("✗ Validation Errors:").FontColor(Colors.Red.Darken2).Bold();
                    foreach (var error in errors)
                    {
                        col.Item().PaddingLeft(20).Text($"• {error}").FontColor(Colors.Red.Darken2).FontSize(10);
                    }
                });
            }
        });
    }

    private void ComposeMatrixTable(IContainer container, PairwiseComparisonMatrix matrix, List<string> labels)
    {
        container.Table(table =>
        {
            int size = matrix.Size;
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(80); // Row labels
                for (int i = 0; i < size; i++)
                {
                    columns.RelativeColumn(1);
                }
            });

            // Header row
            table.Header(header =>
            {
                header.Cell().Background(Colors.Blue.Darken2).Padding(5).AlignCenter().Text("").FontColor(Colors.White).FontSize(9);
                for (int j = 0; j < size; j++)
                {
                    var label = j < labels.Count ? labels[j] : $"{j + 1}";
                    header.Cell().Background(Colors.Blue.Darken2).Padding(5).AlignCenter().Text(label).FontColor(Colors.White).FontSize(9);
                }
            });

            // Data rows
            for (int i = 0; i < size; i++)
            {
                var rowLabel = i < labels.Count ? labels[i] : $"{i + 1}";
                table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(rowLabel).FontSize(9).Bold();
                
                for (int j = 0; j < size; j++)
                {
                    double value;
                    if (i == j)
                    {
                        value = 1.0;
                    }
                    else if (i < j)
                    {
                        var comparison = matrix.Comparisons.FirstOrDefault(c => c.RowIndex == i && c.ColumnIndex == j);
                        value = comparison?.Value.Value ?? 0;
                    }
                    else
                    {
                        var comparison = matrix.Comparisons.FirstOrDefault(c => c.RowIndex == j && c.ColumnIndex == i);
                        value = comparison != null ? 1.0 / comparison.Value.Value : 0;
                    }
                    
                    var bgColor = i == j ? Colors.Blue.Lighten4 : Colors.White;
                    table.Cell().Border(1).BorderColor(Colors.Grey.Lighten2).Background(bgColor).Padding(5).AlignCenter().Text(value.ToString("F3")).FontSize(9);
                }
            }
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Text($"AHP/ANP Decision Analysis - {_model.Name} - Detailed Report").FontSize(8).FontColor(Colors.Grey.Darken1);
    }
}