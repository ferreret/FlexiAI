using System.Net.Http.Json;
using FlexiAI.Abstractions.Models;
using FlexiAI.Abstractions.Repositories;
using FlexiAI.Abstractions.Helpers;
using FlexiAI.Abstractions.Enums;

namespace FlexiAI.Infrastructure.Repositories.Http;

public class HttpBatchRepository : IBatchRepository, IRemoteRepository<Batch>
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public HttpBatchRepository(HttpClient httpClient, string baseUrl)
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

    public async Task<IEnumerable<Batch>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Batch>>($"{_baseUrl}/batches", JsonDefaults.Options) 
               ?? Enumerable.Empty<Batch>();
    }

    public async Task<Batch?> GetByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<Batch>($"{_baseUrl}/batches/{id}", JsonDefaults.Options);
    }

    public async Task<IEnumerable<Batch>> GetPendingAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<Batch>>($"{_baseUrl}/batches/pending", JsonDefaults.Options) 
               ?? Enumerable.Empty<Batch>();
    }

    public async Task SaveAsync(Batch batch)
    {
        await _httpClient.PostAsJsonAsync($"{_baseUrl}/batches", batch, JsonDefaults.Options);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _httpClient.DeleteAsync($"{_baseUrl}/batches/{id}");
    }

    public async Task UpdateStatusAsync(Guid id, BatchStatus status)
    {
        await _httpClient.PatchAsync($"{_baseUrl}/batches/{id}/status", JsonContent.Create(status, options: JsonDefaults.Options));
    }
}
