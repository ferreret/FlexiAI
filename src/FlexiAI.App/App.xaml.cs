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
                services.AddSingleton<IScriptEngine, RoslynScriptEngine>();
                services.AddSingleton<IPipelineEngine, PipelineEngine>();
                
                // ViewModels
                services.AddSingleton<MainViewModel>();
                
                // Vistas
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        await AppHost!.StartAsync();

        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.DataContext = AppHost.Services.GetRequiredService<MainViewModel>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        using (AppHost)
        {
            await AppHost!.StopAsync();
        }

        base.OnExit(e);
    }
}

