using ManTranslator.Application.Interfaces.AI;
using ManTranslator.Application.Interfaces.VectorStore;
using ManTranslator.Domain;
using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace ManTranslator.Infrastructure.Services.Processing;

public class TranslationProcessor
{
    private readonly IEmbeddingService _embedding;
    private readonly IQdrantService _qdrant;

    public TranslationProcessor(IEmbeddingService embedding, IQdrantService qdrant)
    {
        _embedding = embedding;
        _qdrant = qdrant;
    }

    public async Task ProcessJsonFileAsync(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        var traducciones = await JsonSerializer.DeserializeAsync<List<TraduccionMan>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (traducciones == null) return;

        foreach (var t in traducciones)
        {
            t.Id = Guid.NewGuid();
            var vector = await _embedding.GenerateEmbeddingAsync(t.FraseOriginal);
            await _qdrant.SaveTranslationAsync(t, vector);
        }
    }
}