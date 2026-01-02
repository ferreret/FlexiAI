using Microsoft.Extensions.DependencyInjection;
using FlexiAI.Abstractions.Repositories;
using FlexiAI.Infrastructure.Repositories.FileSystem;
using FlexiAI.Infrastructure.Repositories;

namespace FlexiAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFlexiAIInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient();
        services.AddSingleton<RepositoryFactory>();
        
        // Los repositorios se suelen instanciar mediante la factoría según la configuración,
        // pero registramos la factoría aquí.
        
        return services;
    }
}
