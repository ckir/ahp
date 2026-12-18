using AHP.Core.Models;
using AHP.Core.ValueObjects;
using AHP.Solver.AHP;
using FluentAssertions;
using Xunit;

namespace AHP.Tests.AHP;

/// <summary>
/// Tests for <see cref="ConsistencyAnalyzer"/>.
/// </summary>
public sealed class ConsistencyAnalyzerTests
{
    /// <summary>
    /// Tests that a perfectly consistent matrix returns CR = 0.
    /// </summary>
    [Fact]
    public void Analyze_WithPerfectlyConsistentMatrix_ReturnsZeroCR()
    {
        // Perfectly consistent: a12=3, a13=9, a23=3
        var matrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(9)),
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(3))
        });

        var analyzer = new ConsistencyAnalyzer();
        var cr = analyzer.Analyze(matrix);

        cr.Value.Should().BeApproximately(0.0, 1e-6);
        cr.IsAcceptable.Should().BeTrue();
    }

    /// <summary>
    /// Tests that a 2x2 matrix always has CR = 0.
    /// </summary>
    [Fact]
    public void Analyze_With2x2Matrix_ReturnsZeroCR()
    {
        var matrix = PairwiseComparisonMatrix.Create(2, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(5))
        });

        var analyzer = new ConsistencyAnalyzer();
        var cr = analyzer.Analyze(matrix);

        cr.Value.Should().BeApproximately(0.0, 1e-6);
    }

    /// <summary>
    /// Tests that an inconsistent matrix returns CR > 0.
    /// </summary>
    [Fact]
    public void Analyze_WithInconsistentMatrix_ReturnsPositiveCR()
    {
        // Inconsistent: a12=3, a13=5, a23=2 (not perfectly consistent)
        var matrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(5)),
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(2))
        });

        var analyzer = new ConsistencyAnalyzer();
        var cr = analyzer.Analyze(matrix);

        cr.Value.Should().BeGreaterThan(0.0);
    }
}
