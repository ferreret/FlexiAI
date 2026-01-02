using FlexiAI.Abstractions.Enums;

namespace FlexiAI.Abstractions.Models;

public class Document
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    public Metadata Metadata { get; set; } = new();
    public List<StepResult> StepResults { get; set; } = new();
}
