using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Biblioteca.ViewModel
{
    public partial class DetailsPeopleViewModel : ObservableObject
    {
        private readonly ILivroRepository _livroBd;
        private readonly IAluguelRepository _aluguelBd;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;

        public ObservableCollection<Livro> ListaLivros { get; } = new();
        public ObservableCollection<LivroAlugado> AluguelHistorico { get; } = new();
        public ObservableCollection<string> ListaDoacao { get; } = new() { "Arroz", "Feijão", "Frango Grelhado", "Salada de Alface", "Ovos Cozidos", "Banana" };

        [ObservableProperty] private string _textSearchLivro;
        [ObservableProperty] private string _nome;
        [ObservableProperty] private string _email;
        [ObservableProperty] private string _telefone;
        [ObservableProperty] private string _endereco;
        [ObservableProperty] private string _abrirBottomSheet = "false";
        [ObservableProperty] private string _mostrarInfoLivroPesquisado = "false";
        [ObservableProperty] private string _mostrarLivroPesquisado = "false";
        [ObservableProperty] private string _mostrarAreaPesquisaLivro = "true";
        [ObservableProperty] private string _titulo;
        [ObservableProperty] private string _autor;
        [ObservableProperty] private string _genero;
        [ObservableProperty] private string _descricao;
        [ObservableProperty] private int _quantidade;
        [ObservableProperty] private string _preco;
        [ObservableProperty] private DateTime _dataValidade = DateTime.Now;
        [ObservableProperty] private string _doacao;

        private Livro LivroParaAlugar { get; set; }

        public DetailsPeopleViewModel(ILivroRepository livroBd, IAluguelRepository aluguelBd, INavigationService navigationService, IDialogService dialogService)
        {
            _livroBd = livroBd;
            _aluguelBd = aluguelBd;
            _navigationService = navigationService;
            _dialogService = dialogService;

            var pessoa = App.pessoaSelecionada;
            if (pessoa != null)
            {
                Nome = pessoa.Nome; 
                Email = pessoa.Email; 
                Telefone = pessoa.Telefone; 
                Endereco = pessoa.Endereco;
            }
            ListarAlugueisCommand.Execute(null);
        }

        partial void OnTextSearchLivroChanged(string value)
        {
            if (string.IsNullOrEmpty(value)) { ListaLivros.Clear(); return; }
            BuscarLivrosCommand.Execute(value);
        }

        [RelayCommand]
        private async Task ListarAlugueis()
        {
            var pessoa = App.pessoaSelecionada;
            if (pessoa == null) return;
            AluguelHistorico.Clear();
            var alugueis = await _aluguelBd.GetAllAlugueisAsync();
            foreach (var aluguel in alugueis.Where(a => a.UsuarioId == pessoa.Id))
            {
                var livro = await _livroBd.GetLivroById(aluguel.LivroId);
                if (livro != null) 
                    AluguelHistorico.Add(new LivroAlugado { 
                        IdAluguel = aluguel.Id, 
                        Titulo = livro.Titulo, 
                        Autor = livro.Autor, 
                        DataVencimento = aluguel.DataValidade, 
                        Doacao = aluguel.Doacao, 
                        StatusDevolucao = aluguel.Devolvido, 
                        StatusDoacao = aluguel.StatusDoacao, 
                        DataRecebido = aluguel.DataDevolucao, 
                        DataEmprestimo = aluguel.DataEmprestimo 
                    });
            }
        }

        [RelayCommand]
        private async Task BuscarLivros(string p)
        {
            ListaLivros.Clear();
            if (string.IsNullOrWhiteSpace(p)) return;
            var livros = await _livroBd.Search(p);
            foreach (var l in livros) ListaLivros.Add(l);
        }

        [RelayCommand] private void AlugarLivro() => AbrirBottomSheet = "true";

        [RelayCommand]
        private void ConfirmarLivro()
        {
            MostrarLivroPesquisado = "true"; 
            MostrarInfoLivroPesquisado = "false"; 
            MostrarAreaPesquisaLivro = "false"; 
            TextSearchLivro = "";
        }

        [RelayCommand]
        private async Task EntregarLivro(LivroAlugado livro)
        {
            if (await _dialogService.ShowConfirmAsync("Aviso", "Confirma entrega?", "Sim", "Não"))
            {
                var a = await _aluguelBd.GetAluguelById(livro.IdAluguel);
                a.DataDevolucao = DateTime.Now; a.Devolvido = true;
                await _aluguelBd.AttAluguel(a);
                await ListarAlugueis();
            }
        }

        [RelayCommand]
        private async Task EntregarDoacao(LivroAlugado livro)
        {
            if (await _dialogService.ShowConfirmAsync("Aviso", "Confirma doação?", "Sim", "Não"))
            {
                var a = await _aluguelBd.GetAluguelById(livro.IdAluguel);
                a.StatusDoacao = true;
                await _aluguelBd.AttAluguel(a);
                await ListarAlugueis();
            }
        }

        [RelayCommand]
        private async Task ConfirmarAluguel()
        {
            if (await _dialogService.ShowConfirmAsync("Aviso", "Confirmar?", "Sim", "Não") && LivroParaAlugar != null)
            {
                await _aluguelBd.AddAluguel(new Aluguel { 
                    LivroId = LivroParaAlugar.Id, 
                    UsuarioId = App.pessoaSelecionada.Id, 
                    DataEmprestimo = DateTime.Now, 
                    DataValidade = DataValidade, 
                    Doacao = Doacao, 
                    Devolvido = false, 
                    StatusDoacao = false 
                });
                AbrirBottomSheet = "false"; 
                await ListarAlugueis();
            }
        }

        [RelayCommand]
        private void LivroTapped(Livro l)
        {
            if (l != null) 
            { 
                LivroParaAlugar = l; 
                Titulo = l.Titulo; 
                Autor = l.Autor; 
                Genero = l.Genero; 
                Quantidade = l.Quantidade; 
                Preco = l.Preco.ToString("C"); 
                Descricao = l.Descricao; 
                MostrarInfoLivroPesquisado = "true"; 
                TextSearchLivro = ""; 
            }
        }
    }
}
