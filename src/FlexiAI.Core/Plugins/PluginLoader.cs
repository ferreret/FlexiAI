using System.Reflection;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Plugins;

public class PluginLoader
{
    private readonly string _pluginsPath;

    public PluginLoader(string pluginsPath)
    {
        _pluginsPath = pluginsPath;
        if (!Directory.Exists(_pluginsPath))
        {
            Directory.CreateDirectory(_pluginsPath);
        }
    }

    public IEnumerable<Type> DiscoverModules()
    {
        var modules = new List<Type>();
        
        // Cargar desde el assembly actual (módulos integrados)
        modules.AddRange(GetModulesFromAssembly(Assembly.GetExecutingAssembly()));

        // Cargar desde archivos .dll en la carpeta de plugins
        if (Directory.Exists(_pluginsPath))
        {
            var dllFiles = Directory.GetFiles(_pluginsPath, "*.dll");
            foreach (var dll in dllFiles)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(dll);
                    modules.AddRange(GetModulesFromAssembly(assembly));
                }
                catch
                {
                    // Log error loading assembly
                }
            }
        }

        return modules;
    }

    private IEnumerable<Type> GetModulesFromAssembly(Assembly assembly)
    {
        return assembly.GetTypes()
            .Where(t => typeof(IProcessModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
    }
}
