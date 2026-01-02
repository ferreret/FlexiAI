using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Pipeline;

public class ModuleContext : IModuleContext
{
    public Document CurrentDocument { get; }
    public Batch CurrentBatch { get; }
    public IEnumerable<StepResult> PreviousResults { get; }
    public ILogger Logger { get; }

    public ModuleContext(Document document, Batch batch, IEnumerable<StepResult> previousResults, ILogger logger)
    {
        CurrentDocument = document;
        CurrentBatch = batch;
        PreviousResults = previousResults;
        Logger = logger;
    }
}
