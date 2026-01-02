using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Enums;

namespace FlexiAI.Abstractions.Repositories;

public interface IBatchRepository
{
    Task<IEnumerable<Batch>> GetAllAsync();
    Task<Batch?> GetByIdAsync(Guid id);
    Task<IEnumerable<Batch>> GetPendingAsync();
    Task SaveAsync(Batch batch);
    Task DeleteAsync(Guid id);
    Task UpdateStatusAsync(Guid id, BatchStatus status);
}
