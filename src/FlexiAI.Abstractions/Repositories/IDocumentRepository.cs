using FlexiAI.Abstractions.Models;

namespace FlexiAI.Abstractions.Repositories;

public interface IDocumentRepository
{
    Task<IEnumerable<Document>> GetByBatchIdAsync(Guid batchId);
    Task<Document?> GetByIdAsync(Guid id);
    Task SaveAsync(Guid batchId, Document document);
    Task DeleteAsync(Guid id);
    Task<Stream> GetBinaryAsync(Guid id);
    Task SaveBinaryAsync(Guid id, Stream stream);
}
