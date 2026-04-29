using SQLite;

namespace Biblioteca.Model
{
    public class Pessoa
    {
        [AutoIncrement, PrimaryKey]
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Endereco { get; set; }
    }
}
