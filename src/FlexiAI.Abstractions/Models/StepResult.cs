using FlexiAI.Abstractions.Enums;

namespace FlexiAI.Abstractions.Models;

public class StepResult
{
    public Guid StepId { get; set; }
    public DateTime ExecutionDate { get; set; }
    public DocumentStatus Status { get; set; }
    public object? ResultData { get; set; }
    public string? ErrorMessage { get; set; }
}
