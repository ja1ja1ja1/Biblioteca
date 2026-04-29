using SQLite;

namespace Biblioteca.Model
{
    class Emprestimo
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
        private bool StatusEmprestimo { get; set; }  
        public string Doacao { get; set; }
        public Emprestimo(Livro livro,Pessoa pessoa, DateTime dataEmprestimo, DateTime dataValidade, string doacao)
        {
            LivroId = livro.Id;
            UsuarioId = pessoa.Id;
            DataEmprestimo = dataEmprestimo;
            DataValidade = dataValidade;
            Doacao = doacao;
            StatusEmprestimo = false;
        }
        public void Status(bool status)
        {
            StatusEmprestimo = status;
        }

    }
}
