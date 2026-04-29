using Biblioteca.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Database
{
    public class AluguelBd : IAluguelRepository
    {
        private readonly SQLiteAsyncConnection _conn;

        public AluguelBd(SQLiteAsyncConnection conn)
        {
            _conn = conn;
        }

        public async Task Init()
        {
            await _conn.CreateTableAsync<Aluguel>();
        }

        public async Task<List<Aluguel>> GetAllAlugueisAsync()
        {
            return await _conn.Table<Aluguel>().ToListAsync();
        }

        public async Task<Aluguel> GetAluguelById(int Id)
        {
            return await _conn.Table<Aluguel>().Where(i => i.Id == Id).FirstOrDefaultAsync();
        }

        public async Task AddAluguel(Aluguel aluguel)
        {
            await _conn.InsertAsync(aluguel);
        }

        public async Task AttAluguel(Aluguel aluguel)
        {
            await _conn.UpdateAsync(aluguel);
        }

        public async Task DelAluguel(int id)
        {
            await _conn.DeleteAsync<Aluguel>(id);
        }

        public async Task DelTabela()
        {
            await _conn.DropTableAsync<Aluguel>();
        }

        public async Task<List<Aluguel>> Search(string q)
        {
            return await _conn.QueryAsync<Aluguel>("SELECT * FROM Aluguel WHERE Nome LIKE ?", $"{q}%");
        }
    }
}