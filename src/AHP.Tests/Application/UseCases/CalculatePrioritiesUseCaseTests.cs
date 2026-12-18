using AHP.Application.Interfaces;
using AHP.Application.UseCases;
using AHP.Core.Interfaces;
using AHP.Core.Models;
using AHP.Core.ValueObjects;
using AHP.Solver.Interfaces;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace AHP.Tests.Application.UseCases;

/// <summary>
/// Tests for <see cref="CalculatePrioritiesUseCase"/>.
/// </summary>
public sealed class CalculatePrioritiesUseCaseTests
{
    /// <summary>
    /// Tests that executing with a valid hierarchical model returns priorities for all levels.
    /// </summary>
    [Fact]
    public async Task Execute_WithValidHierarchicalModel_ReturnsPrioritiesForAllLevels()
    {
        var model = TestModelFactory.CreateCarExample();
        var calculator = Substitute.For<IPriorityCalculator>();
        var networkCalculator = Substitute.For<INetworkPriorityCalculator>();
        var sensitivityAnalyzer = Substitute.For<ISensitivityAnalyzer>();
        var repository = Substitute.For<IModelRepository>();

        repository.GetById(model.Id).Returns(model);

        // Setup mock calculator to return valid priority vectors
        var criteriaWeights = new Weight[]
        {
            Weight.FromDouble(0.648),
            Weight.FromDouble(0.230),
            Weight.FromDouble(0.122)
        };
        var criteriaPriority = new PriorityVector(criteriaWeights, new ConsistencyRatio(0.05), true);

        var altWeights = new Weight[]
        {
            Weight.FromDouble(0.5),
            Weight.FromDouble(0.3),
            Weight.FromDouble(0.2)
        };
        var altPriority = new PriorityVector(altWeights, new ConsistencyRatio(0.03), true);

        calculator.Calculate(Arg.Any<PairwiseComparisonMatrix>())
            .Returns(criteriaPriority, altPriority, altPriority, altPriority);

        var useCase = new CalculatePrioritiesUseCase(calculator, networkCalculator, sensitivityAnalyzer, repository);

        var result = await useCase.Execute(model.Id);

        result.Should().NotBeNull();
        result.CriteriaWeights.Should().NotBeNull();
        result.CriteriaWeights.Should().HaveCount(3);
        result.AlternativeWeights.Should().NotBeNull();
        result.ConsistencyRatios.Should().NotBeNull();
        result.ConsistencyRatios.All(cr => cr.IsAcceptable || cr.Value < 0.2).Should().BeTrue();
    }

    /// <summary>
    /// Tests that executing with a non-existent model throws an exception.
    /// </summary>
    [Fact]
    public async Task Execute_WithNonExistentModel_ThrowsException()
    {
        var calculator = Substitute.For<IPriorityCalculator>();
        var networkCalculator = Substitute.For<INetworkPriorityCalculator>();
        var sensitivityAnalyzer = Substitute.For<ISensitivityAnalyzer>();
        var repository = Substitute.For<IModelRepository>();

        repository.GetById(Arg.Any<ModelId>()).Returns((IModel?)null);

        var useCase = new CalculatePrioritiesUseCase(calculator, networkCalculator, sensitivityAnalyzer, repository);

        var act = async () => await useCase.Execute(ModelId.New());

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
