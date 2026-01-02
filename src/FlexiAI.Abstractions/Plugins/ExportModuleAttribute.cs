namespace FlexiAI.Abstractions.Plugins;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ExportModuleAttribute : Attribute
{
    public string Category { get; }

    public ExportModuleAttribute(string category = "General")
    {
        Category = category;
    }
}
