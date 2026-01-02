using System.Collections.Concurrent;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Plugins;

public class RoslynScriptEngine : IScriptEngine
{
    private readonly ConcurrentDictionary<string, Script<object>> _scriptCache = new();

    public async Task<T> ExecuteAsync<T>(string code, object globals)
    {
        if (string.IsNullOrWhiteSpace(code)) return default!;

        var script = _scriptCache.GetOrAdd(code, c => 
        {
            var options = ScriptOptions.Default
                .WithReferences(typeof(ScriptGlobals).Assembly, typeof(Abstractions.Models.Document).Assembly)
                .WithImports("System", "System.Linq", "System.Collections.Generic", "FlexiAI.Abstractions.Models", "FlexiAI.Abstractions.Plugins");
            
            return CSharpScript.Create<object>(c, options, globals.GetType());
        });

        var state = await script.RunAsync(globals);
        return state.ReturnValue is T result ? result : default!;
    }
}
