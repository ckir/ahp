using AHP.Core.Models;
using AHP.Core.ValueObjects;
using AHP.Solver.AHP;
using FluentAssertions;
using Xunit;

namespace AHP.Tests.AHP;

/// <summary>
/// Tests for <see cref="PriorityCalculator"/>.
/// </summary>
public sealed class PriorityCalculatorTests
{
    /// <summary>
    /// Tests that priority calculator matches Saaty's car example for criteria weights.
    /// </summary>
    [Fact]
    public void PriorityCalculator_Calculate_WithKnownMatrix_MatchesSaatyExample()
    {
        // Saaty's car example: criteria weights matrix
        var criteriaMatrix = new double[,] { { 1, 3, 5 }, { 1 / 3.0, 1, 2 }, { 1 / 5.0, 1 / 2.0, 1 } };
        var matrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromDouble(3)),
            new Comparison(0, 2, ComparisonValue.FromDouble(5)),
            new Comparison(1, 2, ComparisonValue.FromDouble(2))
        });

        var calc = new PriorityCalculator();
        var weights = calc.Calculate(matrix);

        weights.Weights[0].Value.Should().BeApproximately(0.648, 0.01);
        weights.Weights[1].Value.Should().BeApproximately(0.230, 0.01);
        weights.Weights[2].Value.Should().BeApproximately(0.122, 0.01);
        weights.Converged.Should().BeTrue();
    }

    /// <summary>
    /// Tests that priority calculator works for a perfectly consistent matrix.
    /// </summary>
    [Fact]
    public void Calculate_WithPerfectlyConsistentMatrix_ReturnsExactWeights()
    {
        // Perfectly consistent: a12=3, a13=9, a23=3
        var matrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(9)),
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(3))
        });

        var calc = new PriorityCalculator();
        var weights = calc.Calculate(matrix);

        weights.Weights[0].Value.Should().BeApproximately(0.6923, 0.001);
        weights.Weights[1].Value.Should().BeApproximately(0.2308, 0.001);
        weights.Weights[2].Value.Should().BeApproximately(0.0769, 0.001);
        weights.ConsistencyRatio.Value.Should().BeApproximately(0.0, 1e-6);
    }
}
