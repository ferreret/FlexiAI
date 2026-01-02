using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Abstractions.Pipeline;
using FlexiAI.Core.Pipeline;
using FlexiAI.Core.Plugins;
using FlexiAI.Tests.Mocks;
using Moq;
using Xunit;

namespace FlexiAI.Tests;

public class PipelineEngineTests
{
    [Fact]
    public async Task PipelineEngine_Should_ExecuteSuccess()
    {
        // Arrange
        var registry = new ModuleRegistry();
        registry.RegisterModule(typeof(MockModule));
        
        var engine = new PipelineEngine(registry);
        var doc = new Document { Name = "test.pdf" };
        var batch = new Batch { Name = "B1" };
        var config = new Configuration { Name = "C1" };
        config.Steps.Add(new PipelineStep
        {
            Order = 1,
            ModuleId = "MockModule",
            Name = "Step 1"
        });

        // Act
        var result = await engine.ExecuteAsync(doc, batch, config);

        // Assert
        Assert.True(result.Success);
        Assert.Single(result.StepResults);
        Assert.Equal(Abstractions.Enums.DocumentStatus.Completed, doc.Status);
    }

    [Fact]
    public async Task PipelineEngine_Should_HandleError()
    {
        // Arrange
        var registry = new ModuleRegistry();
        // No registramos el módulo para forzar un error
        
        var engine = new PipelineEngine(registry);
        var doc = new Document { Name = "test.pdf" };
        var batch = new Batch { Name = "B1" };
        var config = new Configuration { Name = "C1" };
        config.Steps.Add(new PipelineStep
        {
            Order = 1,
            ModuleId = "NonExistentModule",
            Name = "Step 1"
        });

        // Act
        var result = await engine.ExecuteAsync(doc, batch, config);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Módulo no encontrado", result.ErrorMessage);
        Assert.Equal(Abstractions.Enums.DocumentStatus.Error, doc.Status);
    }
}
