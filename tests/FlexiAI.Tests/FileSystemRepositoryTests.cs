using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Infrastructure.Repositories.FileSystem;
using Xunit;

namespace FlexiAI.Tests;

public class FileSystemRepositoryTests : IDisposable
{
    private readonly string _testPath;

    public FileSystemRepositoryTests()
    {
        _testPath = Path.Combine(Path.GetTempPath(), "FlexiAI_Tests_" + Guid.NewGuid());
    }

    public void Dispose()
    {
        if (Directory.Exists(_testPath))
        {
            Directory.Delete(_testPath, true);
        }
    }

    [Fact]
    public async Task ConfigurationRepository_Should_SaveAndLoad()
    {
        // Arrange
        var repo = new FileSystemConfigurationRepository(_testPath);
        var config = new Configuration
        {
            Name = "Test Config",
            Description = "Test Desc"
        };

        // Act
        await repo.SaveAsync(config);
        var loaded = await repo.GetByIdAsync(config.Id);
        var exists = await repo.ExistsAsync(config.Id);
        var all = await repo.GetAllAsync();

        // Assert
        Assert.True(exists);
        Assert.NotNull(loaded);
        Assert.Equal(config.Name, loaded.Name);
        Assert.Single(all);
    }

    [Fact]
    public async Task BatchRepository_Should_SaveAndLoad()
    {
        // Arrange
        var repo = new FileSystemBatchRepository(_testPath);
        var batch = new Abstractions.Models.Batch
        {
            Name = "Test Batch"
        };

        // Act
        await repo.SaveAsync(batch);
        var loaded = await repo.GetByIdAsync(batch.Id);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(batch.Name, loaded.Name);
    }
}
