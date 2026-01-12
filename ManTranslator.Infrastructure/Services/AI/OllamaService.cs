using ManTranslator.Application.Interfaces.AI;
using ManTranslator.Domain;
using ManTranslator.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using static System.Net.WebRequestMethods;

namespace ManTranslator.Infrastructure.Services.AI;

public class OllamaService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;

    public OllamaService(HttpClient httpClient, IOptions<AIOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<string> GetCynicalTranslationAsync(string userPhrase, IEnumerable<TraduccionMan> context)
    {
        var prompt = new StringBuilder();
        prompt.AppendLine("### INSTRUCCIÓN DE SISTEMA");
        prompt.AppendLine("Sos un motor de traducción de intenciones ocultas. Tu tarea es mapear la ENTRADA a una SALIDA cínica.");
        prompt.AppendLine("REGLA DE FALLBACK: Si la frase no está en los ejemplos, extrae el sustantivo/verbo principal y crea una frase que termine en 'para ver si la puedo poner'.");

        prompt.AppendLine("\n### DICCIONARIO DE EJEMPLOS:");
        foreach (var item in context)
        {
            prompt.AppendLine($"[ORIGINAL]: \"{item.FraseOriginal}\" -> [TRADUCCIÓN]: \"{item.SignificadoReal}\"");
        }

        prompt.AppendLine($"\n[ENTRADA DEL USUARIO]: \"{userPhrase}\"");
        prompt.AppendLine("### RESPUESTA (Solo el texto del significado):");
        prompt.Append("TRADUCCIÓN: ");

        var request = new
        {
            model = _options.ModelName,
            prompt = prompt.ToString(),
            stream = false,
            options = new
            {
                temperature = 0.2,
                stop = new[] { "[ORIGINAL]:", "###" }
            }
        };

        var res = await _httpClient.PostAsJsonAsync("api/generate", request);
        var content = await res.Content.ReadFromJsonAsync<JsonElement>();

        return content.GetProperty("response").GetString()?.Replace("TRADUCCIÓN:", "").Replace("\"", "").Trim() ?? "No se pudo decodificar.";
    }
}