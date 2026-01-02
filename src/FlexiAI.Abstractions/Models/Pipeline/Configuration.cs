namespace FlexiAI.Abstractions.Models.Pipeline;

public class Configuration
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<PipelineStep> Steps { get; set; } = new();
    public DateTime LastModifiedDate { get; set; } = DateTime.UtcNow;
}
