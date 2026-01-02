using System.Reflection;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Plugins;

public class ModuleRegistry
{
    private readonly Dictionary<string, Type> _moduleTypes = new();
    private readonly Dictionary<string, string> _moduleCategories = new();

    public void RegisterModule(Type moduleType)
    {
        if (!typeof(IProcessModule).IsAssignableFrom(moduleType))
            throw new ArgumentException($"El tipo {moduleType.Name} no implementa IProcessModule");

        var instance = Activator.CreateInstance(moduleType) as IProcessModule;
        if (instance != null)
        {
            _moduleTypes[instance.Id] = moduleType;
            
            var exportAttr = moduleType.GetCustomAttribute<ExportModuleAttribute>();
            _moduleCategories[instance.Id] = exportAttr?.Category ?? "General";
        }
    }

    public IEnumerable<IProcessModule> GetAvailableModules()
    {
        return _moduleTypes.Values.Select(t => Activator.CreateInstance(t) as IProcessModule)!;
    }

    public IProcessModule? CreateInstance(string moduleId)
    {
        if (_moduleTypes.TryGetValue(moduleId, out var type))
        {
            return Activator.CreateInstance(type) as IProcessModule;
        }
        return null;
    }

    public string GetCategory(string moduleId)
    {
        return _moduleCategories.TryGetValue(moduleId, out var category) ? category : "General";
    }
}
