using FlexiAI.Abstractions.Models;

namespace FlexiAI.Abstractions.Plugins;

public interface IModuleContext
{
    Document CurrentDocument { get; }
    Batch CurrentBatch { get; }
    IEnumerable<StepResult> PreviousResults { get; }
    ILogger Logger { get; }
}

public interface ILogger
{
    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? ex = null);
}
