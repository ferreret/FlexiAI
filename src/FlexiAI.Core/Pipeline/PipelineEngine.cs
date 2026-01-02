using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Abstractions.Pipeline;
using FlexiAI.Abstractions.Plugins;
using FlexiAI.Core.Plugins;

namespace FlexiAI.Core.Pipeline;

public class PipelineEngine : IPipelineEngine
{
    private readonly ModuleRegistry _moduleRegistry;
    private readonly IScriptEngine? _scriptEngine;
    private readonly ILogger _logger;

    public event EventHandler<PipelineEventArgs>? OnPipelineStart;
    public event EventHandler<PipelineEventArgs>? OnPipelineEnd;
    public event EventHandler<StepEventArgs>? OnStepStart;
    public event EventHandler<StepEventArgs>? OnStepEnd;
    public event EventHandler<PipelineErrorEventArgs>? OnError;

    public PipelineEngine(ModuleRegistry moduleRegistry, IScriptEngine? scriptEngine = null, ILogger? logger = null)
    {
        _moduleRegistry = moduleRegistry;
        _scriptEngine = scriptEngine;
        _logger = logger ?? new InternalLogger();
    }

    public async Task<PipelineResult> ExecuteAsync(Document document, Batch batch, Configuration configuration)
    {
        var result = new PipelineResult
        {
            JobId = Guid.NewGuid(),
            StartTime = DateTime.UtcNow,
            Success = true
        };

        OnPipelineStart?.Invoke(this, new PipelineEventArgs { Document = document, Batch = batch });

        try
        {
            var orderedSteps = configuration.Steps.OrderBy(s => s.Order).ToList();
            var stepResults = new List<StepResult>();

            foreach (var step in orderedSteps)
            {
                OnStepStart?.Invoke(this, new StepEventArgs { Document = document, Batch = batch, Step = step });

                try
                {
                    // Lógica de Scripting (Fase 6)
                    if (_scriptEngine != null && !string.IsNullOrWhiteSpace(step.OnStepPreExecuteScript))
                    {
                        var globals = new ScriptGlobals
                        {
                            Document = document,
                            Batch = batch,
                            Metadata = document.Metadata,
                            Logger = _logger
                        };

                        await _scriptEngine.ExecuteAsync<object>(step.OnStepPreExecuteScript, globals);

                        if (globals.SkipStep)
                        {
                            _logger.LogInfo($"Paso '{step.Name}' omitido por script.");
                            continue;
                        }
                    }

                    var module = _moduleRegistry.CreateInstance(step.ModuleId);
                    if (module == null)
                    {
                        throw new Exception($"Módulo no encontrado: {step.ModuleId}");
                    }

                    await module.InitializeAsync(step.ConfigurationJson);
                    
                    var context = new ModuleContext(document, batch, stepResults, _logger);
                    var stepResult = await module.ProcessAsync(context);
                    stepResult.StepId = step.Id;

                    stepResults.Add(stepResult);
                    result.StepResults.Add(stepResult);

                    OnStepEnd?.Invoke(this, new StepEventArgs { Document = document, Batch = batch, Step = step, Result = stepResult });

                    if (stepResult.Status == Abstractions.Enums.DocumentStatus.Error)
                    {
                        result.Success = false;
                        result.ErrorMessage = stepResult.ErrorMessage;
                        break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error en el paso {step.Name}: {ex.Message}", ex);
                    result.Success = false;
                    result.ErrorMessage = ex.Message;
                    OnError?.Invoke(this, new PipelineErrorEventArgs 
                    { 
                        Document = document, 
                        Batch = batch, 
                        Message = ex.Message, 
                        Exception = ex, 
                        Step = step 
                    });
                    break;
                }
            }

            document.StepResults.AddRange(result.StepResults.Where(sr => !document.StepResults.Any(existing => existing.StepId == sr.StepId)));
            document.Status = result.Success ? Abstractions.Enums.DocumentStatus.Completed : Abstractions.Enums.DocumentStatus.Error;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
            _logger.LogError($"Error crítico en el pipeline: {ex.Message}", ex);
        }
        finally
        {
            result.EndTime = DateTime.UtcNow;
            OnPipelineEnd?.Invoke(this, new PipelineEventArgs { Document = document, Batch = batch });
        }

        return result;
    }
}
