using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;

namespace FlexiAI.Abstractions.Pipeline;

public class PipelineContext
{
    public Document CurrentDocument { get; set; } = null!;
    public Batch CurrentBatch { get; set; } = null!;
    public Configuration Configuration { get; set; } = null!;
    public List<StepResult> Results { get; } = new();
    public Metadata SharedData { get; } = new();
}
