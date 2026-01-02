using FlexiAI.Abstractions.Repositories;
using FlexiAI.Infrastructure.Repositories.FileSystem;
using FlexiAI.Infrastructure.Repositories.Http;
using Microsoft.Extensions.DependencyInjection;

namespace FlexiAI.Infrastructure.Repositories;

public class RepositoryFactory
{
    private readonly IServiceProvider _serviceProvider;

    public RepositoryFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IConfigurationRepository GetConfigurationRepository(bool isRemote, string pathOrUrl)
    {
        if (isRemote)
        {
            var httpClient = _serviceProvider.GetRequiredService<HttpClient>();
            return new HttpConfigurationRepository(httpClient, pathOrUrl);
        }
        return new FileSystemConfigurationRepository(pathOrUrl);
    }

    // De forma similar para Batch y Document
    public IBatchRepository GetBatchRepository(bool isRemote, string pathOrUrl)
    {
        if (isRemote)
        {
            var httpClient = _serviceProvider.GetRequiredService<HttpClient>();
            return new HttpBatchRepository(httpClient, pathOrUrl);
        }
        return new FileSystemBatchRepository(pathOrUrl);
    }
}
