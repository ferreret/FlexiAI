using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Abstractions.Repositories;

namespace FlexiAI.Infrastructure.Repositories.FileSystem;

public class FileSystemConfigurationRepository : FileSystemRepositoryBase, IConfigurationRepository
{
    public FileSystemConfigurationRepository(string rootPath) : base(rootPath) { }

    public async Task<IEnumerable<Configuration>> GetAllAsync()
    {
        var files = Directory.GetFiles(RootPath, "*.json");
        var configs = new List<Configuration>();
        foreach (var file in files)
        {
            var config = await LoadJsonAsync<Configuration>(file);
            if (config != null) configs.Add(config);
        }
        return configs;
    }

    public async Task<Configuration?> GetByIdAsync(Guid id)
    {
        return await LoadJsonAsync<Configuration>(GetFilePath(id));
    }

    public async Task SaveAsync(Configuration configuration)
    {
        await SaveJsonAsync(GetFilePath(configuration.Id), configuration);
    }

    public async Task DeleteAsync(Guid id)
    {
        var path = GetFilePath(id);
        if (File.Exists(path)) File.Delete(path);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await Task.FromResult(File.Exists(GetFilePath(id)));
    }
}
