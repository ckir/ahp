using AHP.Core.Models;
using AHP.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace AHP.Tests.Infrastructure.Persistence;

/// <summary>
/// Tests for <see cref="JsonModelRepository"/>.
/// </summary>
public sealed class JsonModelRepositoryTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly JsonModelRepository _repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonModelRepositoryTests"/> class.
    /// </summary>
    public JsonModelRepositoryTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), "ahp_test_" + Guid.NewGuid().ToString("N")[..8]);
        Directory.CreateDirectory(_testDirectory);
        _repository = new JsonModelRepository(new JsonModelSerializer(), _testDirectory);
    }

    /// <summary>
    /// Tests that saving and loading a model preserves all data.
    /// </summary>
    [Fact]
    public async Task SaveAndLoad_RoundTrip_PreservesAllData()
    {
        var model = TestModelFactory.CreateCarExample();

        await _repository.SaveAsync(model);
        var loaded = await _repository.GetById(model.Id);

        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be(model.Name);
        loaded.Goal.Should().Be(model.Goal);
        loaded.Id.Should().Be(model.Id);
        loaded.GetAllElements().Should().HaveCount(model.GetAllElements().Count());
    }

    /// <summary>
    /// Tests that saving multiple models works correctly.
    /// </summary>
    [Fact]
    public async Task SaveMultiple_AllModelsRetrievable()
    {
        var model1 = TestModelFactory.CreateCarExample();
        var model2 = TestModelFactory.CreateCarExample();

        await _repository.SaveAsync(model1);
        await _repository.SaveAsync(model2);

        var loaded1 = await _repository.GetById(model1.Id);
        var loaded2 = await _repository.GetById(model2.Id);

        loaded1.Should().NotBeNull();
        loaded2.Should().NotBeNull();
        loaded1!.Id.Should().Be(model1.Id);
        loaded2!.Id.Should().Be(model2.Id);
    }

    /// <summary>
    /// Tests that getting a non-existent model returns null.
    /// </summary>
    [Fact]
    public async Task GetById_NonExistent_ReturnsNull()
    {
        var result = await _repository.GetById(ModelId.New());
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that GetAllAsync returns all saved models.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_ReturnsAllModels()
    {
        var model1 = TestModelFactory.CreateCarExample();
        var model2 = TestModelFactory.CreateCarExample();

        await _repository.SaveAsync(model1);
        await _repository.SaveAsync(model2);

        var all = await _repository.GetAllAsync();
        all.Should().HaveCount(2);
    }

    /// <summary>
    /// Tests that deleting a model removes it from storage.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_ExistingModel_ReturnsTrue()
    {
        var model = TestModelFactory.CreateCarExample();
        await _repository.SaveAsync(model);

        var deleted = await _repository.DeleteAsync(model.Id);
        deleted.Should().BeTrue();

        var loaded = await _repository.GetById(model.Id);
        loaded.Should().BeNull();
    }

    /// <summary>
    /// Tests that deleting a non-existent model returns false.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_NonExistent_ReturnsFalse()
    {
        var deleted = await _repository.DeleteAsync(ModelId.New());
        deleted.Should().BeFalse();
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }
}
