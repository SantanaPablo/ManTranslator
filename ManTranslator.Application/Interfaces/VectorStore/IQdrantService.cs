using ManTranslator.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManTranslator.Application.Interfaces.VectorStore
{
    public interface IQdrantService
    {
        Task EnsureCollectionExistsAsync();
        Task SaveTranslationAsync(TraduccionMan traduccion, float[] vector);
        Task<IEnumerable<TraduccionMan>> SearchSimilarAsync(float[] vector, int limit = 3);
    }
}
