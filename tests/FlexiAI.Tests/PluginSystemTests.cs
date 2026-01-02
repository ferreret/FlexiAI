using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Plugins;
using FlexiAI.Core.Plugins;
using FlexiAI.Tests.Mocks;
using Moq;
using Xunit;

namespace FlexiAI.Tests;

public class PluginSystemTests
{
    [Fact]
    public void ModuleRegistry_Should_RegisterAndCreateInstance()
    {
        // Arrange
        var registry = new ModuleRegistry();

        // Act
        registry.RegisterModule(typeof(MockModule));
        var modules = registry.GetAvailableModules();
        var instance = registry.CreateInstance("MockModule");

        // Assert
        Assert.Single(modules);
        Assert.NotNull(instance);
        Assert.Equal("MockModule", instance.Id);
        Assert.Equal("Test", registry.GetCategory("MockModule"));
    }

    [Fact]
    public async Task MockModule_Should_ProcessCorrectly()
    {
        // Arrange
        var module = new MockModule();
        var contextMock = new Mock<IModuleContext>();
        var doc = new Document { Id = Guid.NewGuid(), Name = "test.pdf" };
        contextMock.Setup(c => c.CurrentDocument).Returns(doc);

        // Act
        var result = await module.ProcessAsync(contextMock.Object);

        // Assert
        Assert.Equal(FlexiAI.Abstractions.Enums.DocumentStatus.Completed, result.Status);
        Assert.NotNull(result.ResultData);
    }
}
