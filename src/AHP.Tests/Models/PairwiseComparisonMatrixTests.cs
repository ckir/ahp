using AHP.Core.Models;
using AHP.Core.ValueObjects;
using AHP.Solver.AHP;
using FluentAssertions;
using Xunit;

namespace AHP.Tests.Models;

/// <summary>
/// Tests for <see cref="PairwiseComparisonMatrix"/>.
/// </summary>
public sealed class PairwiseComparisonMatrixTests
{
    /// <summary>
    /// Tests that creating a matrix with valid comparisons returns a matrix with correct properties.
    /// </summary>
    [Fact]
    public void Create_WithValidComparisons_ReturnsMatrix()
    {
        var matrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(5)),
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(2))
        });

        matrix.Size.Should().Be(3);
        matrix.IsReciprocal.Should().BeTrue();
    }

    /// <summary>
    /// Tests that a perfectly consistent matrix returns a consistency ratio of zero.
    /// </summary>
    [Fact]
    public void ConsistencyRatio_WithPerfectConsistency_ReturnsZero()
    {
        // 3x3 matrix with perfect consistency: a12=3, a13=9, a23=3
        var matrix = PairwiseComparisonMatrix.Create(3, new[]
        {
            new Comparison(0, 1, ComparisonValue.FromSaatyScale(3)),
            new Comparison(0, 2, ComparisonValue.FromSaatyScale(9)),
            new Comparison(1, 2, ComparisonValue.FromSaatyScale(3))
        });

        var analyzer = new ConsistencyAnalyzer();
        var cr = analyzer.Analyze(matrix);

        cr.Value.Should().BeApproximately(0.0, 1e-6);
    }
}
