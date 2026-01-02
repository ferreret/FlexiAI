using FlexiAI.Abstractions.Models.Pipeline;

namespace FlexiAI.Abstractions.Repositories;

public interface IConfigurationRepository
{
    Task<IEnumerable<Configuration>> GetAllAsync();
    Task<Configuration?> GetByIdAsync(Guid id);
    Task SaveAsync(Configuration configuration);
    Task DeleteAsync(Guid id);
    Task<bool> ExistsAsync(Guid id);
}
