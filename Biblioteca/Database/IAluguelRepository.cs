using Biblioteca.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Database
{
    public interface IAluguelRepository
    {
        Task Init();
        Task<List<Aluguel>> GetAllAlugueisAsync();
        Task<Aluguel> GetAluguelById(int id);
        Task AddAluguel(Aluguel aluguel);
        Task AttAluguel(Aluguel aluguel);
        Task DelAluguel(int id);
    }
}
