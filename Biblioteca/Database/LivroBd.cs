using Biblioteca.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Database
{
    public class LivroBd : ILivroRepository
    {
        private readonly SQLiteAsyncConnection _conn;

        public LivroBd(SQLiteAsyncConnection conn)
        {
            _conn = conn;
        }

        public async Task Init()
        {
            if (_conn == null)
                return;

            await _conn.CreateTableAsync<Model.Livro>();
        }

        public async Task<List<Model.Livro>> GetAllBooksAsync()
        {
            return await _conn.Table<Model.Livro>().ToListAsync();
        }

        public async Task<Model.Livro> GetLivroById(int Id)
        {
            return await _conn.Table<Model.Livro>().Where(i => i.Id == Id).FirstOrDefaultAsync();
        }

        public async Task AddLivro(Livro livro)
        {
            await _conn.InsertAsync(livro);
        }

        public async Task AttLivro(Livro livro)
        {
            await _conn.UpdateAsync(livro);
        }

        public async Task DelLivro(Livro livro)
        {
            await _conn.DeleteAsync(livro);
        }

        public async Task<List<Livro>> Search(string q)
        {
            return await _conn.QueryAsync<Livro>("SELECT * FROM Livro WHERE Titulo LIKE ?", $"{q}%");
        }
    }
}