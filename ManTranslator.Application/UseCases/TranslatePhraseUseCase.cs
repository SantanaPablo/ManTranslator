using ManTranslator.Application.Interfaces;
using ManTranslator.Application.Interfaces.AI;
using ManTranslator.Application.Interfaces.VectorStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManTranslator.Application.UseCases
{
    public class TranslatePhraseUseCase
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IQdrantService _qdrantService;
        private readonly IAIService _aiService;

        public TranslatePhraseUseCase(
            IEmbeddingService embeddingService,
            IQdrantService qdrantService,
            IAIService aiService)
        {
            _embeddingService = embeddingService;
            _qdrantService = qdrantService;
            _aiService = aiService;
        }

        public async Task<string> ExecuteAsync(string userPhrase)
        {
            // Convertir la frase del usuario a vector
            var vector = await _embeddingService.GenerateEmbeddingAsync(userPhrase);

            // Buscar en Qdrant las traducciones más parecidas (contexto)
            var context = await _qdrantService.SearchSimilarAsync(vector);

            // Pedirle a Ollama que genere la traducción final usando el contexto
            var result = await _aiService.GetCynicalTranslationAsync(userPhrase, context);

            return result;
        }
    }

}
