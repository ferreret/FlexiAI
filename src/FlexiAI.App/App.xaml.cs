using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FlexiAI.App.ViewModels;
using FlexiAI.Core.Pipeline;
using FlexiAI.Core.Plugins;
using FlexiAI.Abstractions.Pipeline;
using FlexiAI.Abstractions.Plugins;

namespace FlexiAI.App;

public partial class App : Application
{
    public static IHost? AppHost { get; private set; }

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((hostContext, services) =>
            {
                // Servicios del Core
                services.AddSingleton<ModuleRegistry>();
                services.AddSingleton<ILogger, InternalLogger>();
                services.AddSingleton<IScriptEngine, RoslynScriptEngine>();
                services.AddSingleton<IPipelineEngine, PipelineEngine>();
                
                // ViewModels
                services.AddSingleton<MainViewModel>();
                
                // Vistas
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            AppHost!.Start();

            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = AppHost.Services.GetRequiredService<MainViewModel>();
            
            this.MainWindow = mainWindow;
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            var innerMsg = ex.InnerException?.Message ?? "No hay detalles adicionales.";
            MessageBox.Show($"Error fatal en el arranque: {ex.Message}\n\n{innerMsg}", "Error de Inicialización", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (AppHost != null)
        {
            await AppHost.StopAsync();
            AppHost.Dispose();
        }

        base.OnExit(e);
    }
}

