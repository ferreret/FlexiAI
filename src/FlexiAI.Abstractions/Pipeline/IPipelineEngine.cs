using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;

namespace FlexiAI.Abstractions.Pipeline;

public interface IPipelineEngine
{
    event EventHandler<PipelineEventArgs>? OnPipelineStart;
    event EventHandler<PipelineEventArgs>? OnPipelineEnd;
    event EventHandler<StepEventArgs>? OnStepStart;
    event EventHandler<StepEventArgs>? OnStepEnd;
    event EventHandler<PipelineErrorEventArgs>? OnError;

    Task<PipelineResult> ExecuteAsync(Document document, Batch batch, Configuration configuration);
}

public class PipelineEventArgs : EventArgs
{
    public Document Document { get; init; } = null!;
    public Batch Batch { get; init; } = null!;
}

public class StepEventArgs : PipelineEventArgs
{
    public PipelineStep Step { get; init; } = null!;
    public StepResult? Result { get; init; }
}

public class PipelineErrorEventArgs : PipelineEventArgs
{
    public string Message { get; init; } = string.Empty;
    public Exception? Exception { get; init; }
    public PipelineStep? Step { get; init; }
}
