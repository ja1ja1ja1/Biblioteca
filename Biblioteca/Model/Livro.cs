using SQLite;

namespace Biblioteca.Model
{
    public class Livro
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Imagem { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Genero { get; set; }
        public Double Preco { get; set; }
        public string Descricao { get; set; }
        public DateTime Recebido { get; set; }
        public bool Disponivel { get; set; }//pode retirar
        public bool Fechado { get; set; }//pode retirar
        public int Quantidade { get; set; }
    }
}
