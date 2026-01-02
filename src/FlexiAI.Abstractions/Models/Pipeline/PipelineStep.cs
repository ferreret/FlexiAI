namespace FlexiAI.Abstractions.Models.Pipeline;

public class PipelineStep
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Order { get; set; }
    public string ModuleId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ConfigurationJson { get; set; } = "{}";
    public string? OnStepPreExecuteScript { get; set; }
}
