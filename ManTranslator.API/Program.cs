using ManTranslator.Application.Interfaces.AI;
using ManTranslator.Application.Interfaces.VectorStore;
using ManTranslator.Application.UseCases;
using ManTranslator.Infrastructure.Configuration;
using ManTranslator.Infrastructure.Services.AI;
using ManTranslator.Infrastructure.Services.Processing;
using ManTranslator.Infrastructure.Services.VectorStore;
using Microsoft.Extensions.Options;
using Qdrant.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.Configure<QdrantOptions>(builder.Configuration.GetSection("Qdrant"));
builder.Services.Configure<AIOptions>(builder.Configuration.GetSection("AI"));

builder.Services.AddSingleton(sp => {
    var opt = sp.GetRequiredService<IOptions<QdrantOptions>>().Value;
    return new QdrantClient(opt.Host, opt.Port);
});

builder.Services.AddHttpClient<IEmbeddingService, OllamaEmbeddingService>((sp, client) => {
    client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<AIOptions>>().Value.OllamaBaseUrl);
});

builder.Services.AddHttpClient<IAIService, OllamaService>((sp, client) => {
    client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<AIOptions>>().Value.OllamaBaseUrl);
});

builder.Services.AddScoped<IQdrantService, QdrantService>();
builder.Services.AddScoped<TranslationProcessor>();
builder.Services.AddScoped<TranslatePhraseUseCase>();
builder.Services.AddHostedService<QdrantInitializerHostedService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseCors("AllowAll");
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();