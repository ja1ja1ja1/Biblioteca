using Biblioteca.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Database
{
    public interface IPessoaRepository
    {
        Task Init();
        Task<List<Pessoa>> GetAllPeoplesAsync();
        Task<Pessoa> GetPessoaById(int id);
        Task AddPeople(Pessoa pessoa);
        Task AttPeople(Pessoa pessoa);
        Task DelPeople(int id);
        Task<List<Pessoa>> Search(string query);
    }
}
