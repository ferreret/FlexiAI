using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Pipeline;

public class InternalLogger : ILogger
{
    public void LogInfo(string message) => Console.WriteLine($"[INFO] {DateTime.Now:T}: {message}");
    public void LogWarning(string message) => Console.WriteLine($"[WARN] {DateTime.Now:T}: {message}");
    public void LogError(string message, Exception? ex = null) 
    {
        Console.WriteLine($"[ERROR] {DateTime.Now:T}: {message}");
        if (ex != null) Console.WriteLine(ex);
    }
}
