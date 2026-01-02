using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Plugins;

public class ScriptGlobals
{
    public Document Document { get; set; } = null!;
    public Batch Batch { get; set; } = null!;
    public Metadata Metadata { get; set; } = null!;
    public ILogger Logger { get; set; } = null!;
    
    // Propiedad para que el script pueda indicar que se debe saltar el paso
    public bool SkipStep { get; set; } = false;
}
