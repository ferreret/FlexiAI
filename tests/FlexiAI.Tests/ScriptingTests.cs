using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Core.Pipeline;
using FlexiAI.Core.Plugins;
using Xunit;

namespace FlexiAI.Tests;

public class ScriptingTests
{
    [Fact]
    public async Task RoslynScriptEngine_Should_ExecuteSimpleScript()
    {
        // Arrange
        var engine = new RoslynScriptEngine();
        var globals = new ScriptGlobals { Metadata = new Metadata() };
        string code = "Metadata[\"Key\"] = \"Value\"; return 42;";

        // Act
        var result = await engine.ExecuteAsync<int>(code, globals);

        // Assert
        Assert.Equal(42, result);
        Assert.Equal("Value", globals.Metadata["Key"]);
    }

    [Fact]
    public async Task PipelineEngine_Should_SkipStep_WhenScriptSetsSkipStep()
    {
        // Arrange
        var registry = new ModuleRegistry();
        // MockModule no es necesario si salta el paso
        var engine = new PipelineEngine(registry, new RoslynScriptEngine());
        var doc = new Document { Name = "test.pdf" };
        var batch = new Batch { Name = "B1" };
        var config = new Configuration { Name = "C1" };
        
        config.Steps.Add(new PipelineStep
        {
            Order = 1,
            ModuleId = "AnyModule",
            Name = "Step to skip",
            OnStepPreExecuteScript = "SkipStep = true;"
        });

        // Act
        var result = await engine.ExecuteAsync(doc, batch, config);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.StepResults); // No debe haber resultados porque se saltó
    }
}
