using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.Tests.Mocks;

[ExportModule("Test")]
public class MockModule : ProcessModuleBase
{
    public override string Id => "MockModule";
    public override string Name => "Módulo de Prueba";
    public override string Description => "Módulo utilizado para tests unitarios";

    public override async Task<StepResult> ProcessAsync(IModuleContext context)
    {
        await Task.Delay(10);
        return CreateSuccessResult(new { Message = "Procesado correctamente", DocId = context.CurrentDocument.Id });
    }
}
