using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Services
{
    public interface IDoacaoService
    {
        Task<List<string>> GetItensDoacaoAsync();
    }
}
