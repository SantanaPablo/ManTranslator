using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManTranslator.Infrastructure.Configuration
{
    public class QdrantOptions
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string CollectionName { get; set; } = string.Empty;
        public ulong VectorSize { get; set; }
    }

    public class AIOptions
    {
        public string OllamaBaseUrl { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public string EmbeddingModelName { get; set; } = string.Empty;
    }
}
