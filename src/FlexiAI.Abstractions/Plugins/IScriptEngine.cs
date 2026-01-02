namespace FlexiAI.Abstractions.Plugins;

public interface IScriptEngine
{
    Task<T> ExecuteAsync<T>(string code, object globals);
}
