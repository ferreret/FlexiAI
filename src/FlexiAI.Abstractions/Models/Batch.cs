using FlexiAI.Abstractions.Enums;

namespace FlexiAI.Abstractions.Models;

public class Batch
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public BatchStatus Status { get; set; } = BatchStatus.Pending;
    public List<Document> Documents { get; set; } = new();
    public Metadata Metadata { get; set; } = new();
}
