using FlexiAI.Abstractions.Models;

namespace FlexiAI.Abstractions.Plugins;

public abstract class ProcessModuleBase : IProcessModule
{
    public abstract string Id { get; }
    public abstract string Name { get; }
    public abstract string Description { get; }
    public virtual string Version => "1.0.0";
    public virtual string? Icon => null;

    protected string ConfigurationJson { get; private set; } = "{}";

    public virtual Task InitializeAsync(string configurationJson)
    {
        ConfigurationJson = configurationJson;
        return Task.CompletedTask;
    }

    public abstract Task<StepResult> ProcessAsync(IModuleContext context);

    public virtual string GetConfigurationSchema() => "{}";

    public virtual bool ValidateConfiguration(string configurationJson) => true;

    protected StepResult CreateSuccessResult(object? data = null)
    {
        return new StepResult
        {
            ExecutionDate = DateTime.UtcNow,
            Status = Enums.DocumentStatus.Completed,
            ResultData = data
        };
    }

    protected StepResult CreateErrorResult(string errorMessage)
    {
        return new StepResult
        {
            ExecutionDate = DateTime.UtcNow,
            Status = Enums.DocumentStatus.Error,
            ErrorMessage = errorMessage
        };
    }
}
