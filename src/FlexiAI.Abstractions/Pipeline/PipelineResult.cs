using FlexiAI.Abstractions.Models;

namespace FlexiAI.Abstractions.Pipeline;

public class PipelineResult
{
    public Guid JobId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool Success { get; set; }
    public List<StepResult> StepResults { get; set; } = new();
    public string? ErrorMessage { get; set; }
}
