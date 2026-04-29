using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Model
{
    public class Aluguel
    {
        [AutoIncrement, PrimaryKey]
        public int Id { get; set; }
        public int LivroId { get; set; }
        public int LivroNome { get; set; }
        public int UsuarioId { get; set; }
        public int UsuarioNome { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataValidade { get; set; }
        public DateTime DataDevolucao { get; set; }
        public bool Devolvido { get; set; }
        public bool StatusDoacao { get; set; }
        public string Doacao { get; set; }
    }
}
