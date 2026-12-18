using AHP.Core.Models;
using AHP.Core.ValueObjects;

namespace AHP.Tests.Infrastructure;

/// <summary>
/// Factory for creating test models.
/// </summary>
public static class TestModelFactory
{
    /// <summary>
    /// Creates Saaty's car example model for testing.
    /// </summary>
    /// <returns>A hierarchical model with criteria and alternatives.</returns>
    public static HierarchicalModel CreateCarExample()
    {
        var modelId = ModelId.New();
        var model = new HierarchicalModel(modelId, "Car Purchase Decision", "Select the best car");

        // Create clusters
        var goalClusterId = ElementId.New();
        var criteriaClusterId = ElementId.New();
        var alternativesClusterId = ElementId.New();

        var goalCluster = new Cluster(goalClusterId, "Goal", "Goal cluster");
        var criteriaCluster = new Cluster(criteriaClusterId, "Criteria", "Criteria for car selection");
        var alternativesCluster = new Cluster(alternativesClusterId, "Alternatives", "Car alternatives");

        model.AddElement(goalCluster);
        model.AddElement(criteriaCluster);
        model.AddElement(alternativesCluster);

        // Create criteria nodes
        var costNodeId = ElementId.New();
        var safetyNodeId = ElementId.New();
        var styleNodeId = ElementId.New();

        var costNode = new Node(costNodeId, "Cost", "Purchase and operating cost", criteriaClusterId);
        var safetyNode = new Node(safetyNodeId, "Safety", "Safety features and ratings", criteriaClusterId);
        var styleNode = new Node(styleNodeId, "Style", "Appearance and design", criteriaClusterId);

        model.AddElement(costNode);
        model.AddElement(safetyNode);
        model.AddElement(styleNode);

        criteriaCluster.AddNode(costNodeId);
        criteriaCluster.AddNode(safetyNodeId);
        criteriaCluster.AddNode(styleNodeId);

        // Create alternatives
        var carAId = ElementId.New();
        var carBId = ElementId.New();
        var carCId = ElementId.New();

        var carA = new Alternative(carAId, "Car A", "Sedan", alternativesClusterId);
        var carB = new Alternative(carBId, "Car B", "SUV", alternativesClusterId);
        var carC = new Alternative(carCId, "Car C", "Sports Car", alternativesClusterId);

        model.AddElement(carA);
        model.AddElement(carB);
        model.AddElement(carC);

        alternativesCluster.AddNode(carAId);
        alternativesCluster.AddNode(carBId);
        alternativesCluster.AddNode(carCId);

        // Set up model structure
        model.SetCriteriaCluster(criteriaClusterId, new[] { costNodeId, safetyNodeId, styleNodeId });
        model.SetAlternativesCluster(alternativesClusterId, new[] { carAId, carBId, carCId });

        // Add comparison matrices (simplified - perfect consistency)
        // Goal -> Criteria (stored under criteria cluster)
        var goalCriteriaMatrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)), // Cost > Safety
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(5)), // Cost > Style
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(2))  // Safety > Style
        });
        model.SetComparisonMatrix(criteriaClusterId, goalCriteriaMatrix);

        // Cost -> Alternatives
        var costMatrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)), // Car A > Car B
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(5)), // Car A > Car C
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(2))  // Car B > Car C
        });
        model.SetComparisonMatrix(costNodeId, costMatrix);

        // Safety -> Alternatives
        var safetyMatrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromDouble(1.0/3.0)), // Car A < Car B
            new Comparison(0, 2, ComparisonValue.FromDouble(1.0/5.0)), // Car A < Car C
            new Comparison(1, 2, ComparisonValue.FromDouble(1.0/2.0))  // Car B < Car C
        });
        model.SetComparisonMatrix(safetyNodeId, safetyMatrix);

        // Style -> Alternatives
        var styleMatrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(5)), // Car A > Car B
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(3)), // Car A > Car C
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(2))  // Car B > Car C
        });
        model.SetComparisonMatrix(styleNodeId, styleMatrix);

        return model;
    }
}
