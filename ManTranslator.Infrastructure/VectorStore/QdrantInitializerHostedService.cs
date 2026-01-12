using ManTranslator.Application.Interfaces.VectorStore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ManTranslator.Infrastructure.Services.VectorStore;

public class QdrantInitializerHostedService : IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<QdrantInitializerHostedService> _logger;

    public QdrantInitializerHostedService(IServiceScopeFactory scopeFactory, ILogger<QdrantInitializerHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando inicialización de Qdrant...");
        using var scope = _scopeFactory.CreateScope();
        var qdrant = scope.ServiceProvider.GetRequiredService<IQdrantService>();
        await qdrant.EnsureCollectionExistsAsync();
        _logger.LogInformation("Qdrant listo para el ManTranslator.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}