using Biblioteca.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Biblioteca.Database
{
    public interface ILivroRepository
    {
        Task Init();
        Task<List<Livro>> GetAllBooksAsync();
        Task<Livro> GetLivroById(int id);
        Task AddLivro(Livro livro);
        Task AttLivro(Livro livro);
        Task DelLivro(Livro livro);
        Task<List<Livro>> Search(string query);
    }
}
