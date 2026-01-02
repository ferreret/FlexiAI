using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Repositories;

namespace FlexiAI.Infrastructure.Repositories.FileSystem;

public class FileSystemDocumentRepository : FileSystemRepositoryBase, IDocumentRepository
{
    private readonly string _binaryPath;

    public FileSystemDocumentRepository(string rootPath) : base(rootPath)
    {
        _binaryPath = Path.Combine(RootPath, "binaries");
        if (!Directory.Exists(_binaryPath))
        {
            Directory.CreateDirectory(_binaryPath);
        }
    }

    private string GetMetadataPath(Guid id) => Path.Combine(RootPath, $"doc_{id}.json");
    private string GetBinaryFilePath(Guid id) => Path.Combine(_binaryPath, id.ToString());

    public async Task<IEnumerable<Document>> GetByBatchIdAsync(Guid batchId)
    {
        // En una implementación FileSystem real, los documentos suelen estar referenciados en el JSON del lote.
        // Aquí buscamos archivos doc_*.json que tengan el batchId si fuera necesario, 
        // pero por ahora dependemos de la carga del Batch para obtener la lista de documentos.
        // Implementación simplificada:
        await Task.CompletedTask;
        return Enumerable.Empty<Document>();
    }

    public async Task<Document?> GetByIdAsync(Guid id)
    {
        return await LoadJsonAsync<Document>(GetMetadataPath(id));
    }

    public async Task SaveAsync(Guid batchId, Document document)
    {
        // Guardamos metadatos del documento
        await SaveJsonAsync(GetMetadataPath(document.Id), document);
    }

    public async Task DeleteAsync(Guid id)
    {
        var meta = GetMetadataPath(id);
        var binary = GetBinaryFilePath(id);
        if (File.Exists(meta)) File.Delete(meta);
        if (File.Exists(binary)) File.Delete(binary);
        await Task.CompletedTask;
    }

    public async Task<Stream> GetBinaryAsync(Guid id)
    {
        var path = GetBinaryFilePath(id);
        if (!File.Exists(path)) throw new FileNotFoundException("Binario no encontrado", path);
        return await Task.FromResult(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read));
    }

    public async Task SaveBinaryAsync(Guid id, Stream stream)
    {
        var path = GetBinaryFilePath(id);
        using var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        await stream.CopyToAsync(fileStream);
    }
}
