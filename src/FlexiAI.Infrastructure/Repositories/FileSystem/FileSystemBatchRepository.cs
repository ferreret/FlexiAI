using FlexiAI.Abstractions.Enums;
using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Repositories;

namespace FlexiAI.Infrastructure.Repositories.FileSystem;

public class FileSystemBatchRepository : FileSystemRepositoryBase, IBatchRepository
{
    public FileSystemBatchRepository(string rootPath) : base(rootPath) { }

    public async Task<IEnumerable<Batch>> GetAllAsync()
    {
        var files = Directory.GetFiles(RootPath, "*.json");
        var batches = new List<Batch>();
        foreach (var file in files)
        {
            var batch = await LoadJsonAsync<Batch>(file);
            if (batch != null) batches.Add(batch);
        }
        return batches;
    }

    public async Task<Batch?> GetByIdAsync(Guid id)
    {
        return await LoadJsonAsync<Batch>(GetFilePath(id));
    }

    public async Task<IEnumerable<Batch>> GetPendingAsync()
    {
        var all = await GetAllAsync();
        return all.Where(b => b.Status == BatchStatus.Pending);
    }

    public async Task SaveAsync(Batch batch)
    {
        await SaveJsonAsync(GetFilePath(batch.Id), batch);
    }

    public async Task DeleteAsync(Guid id)
    {
        var path = GetFilePath(id);
        if (File.Exists(path)) File.Delete(path);
        await Task.CompletedTask;
    }

    public async Task UpdateStatusAsync(Guid id, BatchStatus status)
    {
        var batch = await GetByIdAsync(id);
        if (batch != null)
        {
            batch.Status = status;
            await SaveAsync(batch);
        }
    }
}
