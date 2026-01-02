using System.Net.Http.Json;
using FlexiAI.Abstractions.Models.Pipeline;
using FlexiAI.Abstractions.Repositories;
using FlexiAI.Abstractions.Helpers;

namespace FlexiAI.Infrastructure.Repositories.Http;

public class HttpConfigurationRepository : IConfigurationRepository, IRemoteRepository<Configuration>
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public HttpConfigurationRepository(HttpClient httpClient, string baseUrl)
    {
        _httpClient = httpClient;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<Configuration>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Configuration>>($"{_baseUrl}/configurations", JsonDefaults.Options) 
               ?? Enumerable.Empty<Configuration>();
    }

    public async Task<Configuration?> GetByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<Configuration>($"{_baseUrl}/configurations/{id}", JsonDefaults.Options);
    }

    public async Task SaveAsync(Configuration configuration)
    {
        await _httpClient.PostAsJsonAsync($"{_baseUrl}/configurations", configuration, JsonDefaults.Options);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _httpClient.DeleteAsync($"{_baseUrl}/configurations/{id}");
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        var response = await _httpClient.GetAsync($"{_baseUrl}/configurations/{id}/exists");
        return response.IsSuccessStatusCode;
    }
}
