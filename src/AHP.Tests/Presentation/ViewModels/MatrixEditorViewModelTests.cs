using AHP.Core.ValueObjects;
using AHP.Presentation.ViewModels;
using AHP.Solver.Interfaces;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace AHP.Tests.Presentation.ViewModels;

/// <summary>
/// Tests for <see cref="MatrixEditorViewModel"/>.
/// </summary>
public sealed class MatrixEditorViewModelTests
{
    /// <summary>
    /// Tests that setting a valid comparison value updates the matrix and recalculates consistency ratio.
    /// </summary>
    [Fact]
    public void SetComparison_ValidValue_UpdatesMatrixAndRecalculatesCR()
    {
        // Arrange
        var priorityCalculatorMock = Substitute.For<IPriorityCalculator>();
        var vm = new MatrixEditorViewModel(priorityCalculatorMock, 3);

        // Act
        vm.SetComparison(0, 1, ComparisonValue.FromSaatyScale(3));

        // Assert
        vm.Matrix[0, 1].Value.Should().Be(3);
        vm.Matrix[1, 0].Value.Should().BeApproximately(1.0 / 3.0, 1e-6); // Reciprocal auto-set
        vm.ConsistencyRatio.Should().NotBeNull();
    }
}
