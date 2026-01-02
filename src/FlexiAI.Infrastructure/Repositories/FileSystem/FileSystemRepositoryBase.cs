using System.Text.Json;
using FlexiAI.Abstractions.Helpers;

namespace FlexiAI.Infrastructure.Repositories.FileSystem;

public abstract class FileSystemRepositoryBase
{
    protected readonly string RootPath;

    protected FileSystemRepositoryBase(string rootPath)
    {
        RootPath = rootPath;
        if (!Directory.Exists(RootPath))
        {
            Directory.CreateDirectory(RootPath);
        }
    }

    protected string GetFilePath(Guid id) => Path.Combine(RootPath, $"{id}.json");

    protected async Task SaveJsonAsync<T>(string filePath, T data)
    {
        var json = JsonSerializer.Serialize(data, JsonDefaults.Options);
        await File.WriteAllTextAsync(filePath, json);
    }

    protected async Task<T?> LoadJsonAsync<T>(string filePath)
    {
        if (!File.Exists(filePath)) return default;
        var json = await File.ReadAllTextAsync(filePath);
        return JsonSerializer.Deserialize<T>(json, JsonDefaults.Options);
    }
}
