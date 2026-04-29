using Biblioteca.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Database
{
    public class PessoaBd : IPessoaRepository
    {
        private readonly SQLiteAsyncConnection _conn;

        public PessoaBd(SQLiteAsyncConnection conn)
        {
            _conn = conn;
        }

        public async Task Init()
        {
            await _conn.CreateTableAsync<Model.Pessoa>();
        }

        public async Task<List<Model.Pessoa>> GetAllPeoplesAsync()
        {
            return await _conn.Table<Model.Pessoa>().OrderBy(x => x.Nome).ToListAsync();
        }

        public async Task<Model.Pessoa> GetPessoaById(int Id)
        {
            return await _conn.Table<Model.Pessoa>().Where(i => i.Id == Id).FirstOrDefaultAsync();
        }

        public async Task AddPeople(Pessoa pessoa)
        {
            await _conn.InsertAsync(pessoa);
        }

        public async Task AttPeople(Pessoa pessoa)
        {
            await _conn.UpdateAsync(pessoa);
        }

        public async Task DelPeople(int id)
        {
            await _conn.DeleteAsync<Pessoa>(id);
        }

        public async Task<List<Pessoa>> Search(string q)
        {
            return await _conn.QueryAsync<Pessoa>("SELECT * FROM Pessoa WHERE Nome LIKE ?", $"{q}%");
        }

        public async Task DeletePessoaTableAsync()
        {
            await _conn.DropTableAsync<Pessoa>();
        }
    }
}