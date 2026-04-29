using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Services
{
    public class DoacaoService : IDoacaoService
    {
        public Task<List<string>> GetItensDoacaoAsync()
        {
            // Simulando uma busca que poderia vir de qualquer lugar
            var itens = new List<string>
            {
                "Arroz",
                "Feijão",
                "Frango Grelhado",
                "Salada de Alface",
                "Ovos Cozidos",
                "Banana",
                "Macarrão",
                "Óleo"
            };

            return Task.FromResult(itens);
        }
    }
}
