using ManTranslator.Application.Interfaces.AI;
using ManTranslator.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace ManTranslator.Infrastructure.Services.AI;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;

    public OllamaEmbeddingService(HttpClient httpClient, IOptions<AIOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        var response = await _httpClient.PostAsJsonAsync("api/embeddings", new
        {
            model = _options.EmbeddingModelName,
            prompt = text
        });

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
        return content?.embedding ?? Array.Empty<float>();
    }

    private record EmbeddingResponse(float[] embedding);
}