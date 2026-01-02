using FlexiAI.Abstractions.Models;

namespace FlexiAI.Abstractions.Plugins;

public interface IProcessModule
{
    string Id { get; }
    string Name { get; }
    string Description { get; }
    string Version { get; }
    string? Icon { get; }

    Task InitializeAsync(string configurationJson);
    Task<StepResult> ProcessAsync(IModuleContext context);
    string GetConfigurationSchema();
    bool ValidateConfiguration(string configurationJson);
}
