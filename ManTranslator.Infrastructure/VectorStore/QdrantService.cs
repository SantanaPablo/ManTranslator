using ManTranslator.Application.Interfaces.VectorStore;
using ManTranslator.Domain;
using ManTranslator.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace ManTranslator.Infrastructure.Services.VectorStore;

public class QdrantService : IQdrantService
{
    private readonly QdrantClient _client;
    private readonly QdrantOptions _options;

    public QdrantService(QdrantClient client, IOptions<QdrantOptions> options)
    {
        _client = client;
        _options = options.Value;
    }

    public async Task EnsureCollectionExistsAsync()
    {
        var collections = await _client.ListCollectionsAsync();
        if (!collections.Contains(_options.CollectionName))
        {
            await _client.CreateCollectionAsync(_options.CollectionName,
                new VectorParams { Size = _options.VectorSize, Distance = Distance.Cosine });
        }
    }

    public async Task SaveTranslationAsync(TraduccionMan traduccion, float[] vector)
    {
        await _client.UpsertAsync(_options.CollectionName, new[] {
            new PointStruct {
                Id = traduccion.Id,
                Vectors = vector,
                Payload = {
                    { "frase_original", traduccion.FraseOriginal },
                    { "significado_real", traduccion.SignificadoReal }
                }
            }
        });
    }

    public async Task<IEnumerable<TraduccionMan>> SearchSimilarAsync(float[] vector, int limit = 3)
    {
        var results = await _client.SearchAsync(_options.CollectionName, vector, limit: (uint)limit);
        return results.Select(r => new TraduccionMan
        {
            Id = Guid.Parse(r.Id.Uuid), // FIX para mapeo de UUID
            FraseOriginal = r.Payload["frase_original"].ToString()!,
            SignificadoReal = r.Payload["significado_real"].ToString()!
        });
    }
}