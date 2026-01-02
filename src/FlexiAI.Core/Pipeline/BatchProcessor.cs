using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Abstractions.Pipeline;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Core.Pipeline;

public class BatchProcessor
{
    private readonly IPipelineEngine _pipelineEngine;
    private readonly ILogger _logger;

    public BatchProcessor(IPipelineEngine pipelineEngine, ILogger? logger = null)
    {
        _pipelineEngine = pipelineEngine;
        _logger = logger ?? new InternalLogger();
    }

    public async Task ProcessBatchAsync(Batch batch, Configuration configuration, bool parallel = false)
    {
        _logger.LogInfo($"Iniciando procesamiento del lote: {batch.Name}");
        batch.Status = Abstractions.Enums.BatchStatus.Processing;

        if (parallel)
        {
            var tasks = batch.Documents.Select(doc => _pipelineEngine.ExecuteAsync(doc, batch, configuration));
            await Task.WhenAll(tasks);
        }
        else
        {
            foreach (var doc in batch.Documents)
            {
                await _pipelineEngine.ExecuteAsync(doc, batch, configuration);
            }
        }

        bool allSuccess = batch.Documents.All(d => d.Status == Abstractions.Enums.DocumentStatus.Completed);
        bool anyError = batch.Documents.Any(d => d.Status == Abstractions.Enums.DocumentStatus.Error);

        batch.Status = anyError ? Abstractions.Enums.BatchStatus.Error : Abstractions.Enums.BatchStatus.Completed;
        _logger.LogInfo($"Procesamiento del lote {batch.Name} finalizado con estado: {batch.Status}");
    }
}
