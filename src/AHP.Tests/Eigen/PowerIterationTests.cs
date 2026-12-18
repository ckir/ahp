using AHP.Solver.Eigen;
using FluentAssertions;
using Xunit;

namespace AHP.Tests.Eigen;

/// <summary>
/// Tests for <see cref="PowerIteration"/>.
/// </summary>
public sealed class PowerIterationTests
{
    /// <summary>
    /// Tests that power iteration computes the correct eigenvector for a consistent 3x3 matrix.
    /// </summary>
    [Fact]
    public void Compute_WithConsistent3x3_ReturnsCorrectEigenvector()
    {
        var matrix = new double[,] { { 1, 3, 9 }, { 1 / 3.0, 1, 3 }, { 1 / 9.0, 1 / 3.0, 1 } };
        var result = PowerIteration.Compute(matrix, tolerance: 1e-10, maxIterations: 100);

        result.Converged.Should().BeTrue();
        // Expected: [0.6923, 0.2308, 0.0769] approximately
        result.Eigenvector[0].Should().BeApproximately(0.6923, 1e-3);
        result.Eigenvector[1].Should().BeApproximately(0.2308, 1e-3);
        result.Eigenvector[2].Should().BeApproximately(0.0769, 1e-3);
    }

    /// <summary>
    /// Tests that power iteration converges for a 2x2 matrix.
    /// </summary>
    [Fact]
    public void Compute_With2x2Matrix_Converges()
    {
        var matrix = new double[,] { { 1, 2 }, { 0.5, 1 } };
        var result = PowerIteration.Compute(matrix, tolerance: 1e-10, maxIterations: 100);

        result.Converged.Should().BeTrue();
        result.Eigenvector.Length.Should().Be(2);
        (result.Eigenvector[0] + result.Eigenvector[1]).Should().BeApproximately(1.0, 1e-10);
    }

    /// <summary>
    /// Tests that power iteration handles non-convergent case gracefully.
    /// </summary>
    [Fact]
    public void Compute_WithMaxIterations_ReturnsBestApproximation()
    {
        // Use maxIterations=1 to force non-convergence
        var matrix = new double[,] { { 1, 9 }, { 1 / 9.0, 1 } };
        var result = PowerIteration.Compute(matrix, tolerance: 1e-15, maxIterations: 1);

        // Should return a result even if not fully converged
        result.Eigenvector.Length.Should().Be(2);
        result.Iterations.Should().Be(1);
        result.Converged.Should().BeFalse();
    }
}
