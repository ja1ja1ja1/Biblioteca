using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Model
{
    public class LivroAlugado
    {
        public int IdAluguel { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime DataRecebido { get; set; }
        public bool StatusDevolucao { get; set; }
        public bool StatusDoacao { get; set; }
        public string Doacao { get; set; }
        
    }
}
