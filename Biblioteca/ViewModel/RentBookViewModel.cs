using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Biblioteca.ViewModel
{
    public partial class RentBookViewModel : ObservableObject
    {
        private readonly ILivroRepository _livroRepository;
        private readonly IAluguelRepository _aluguelRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;

        public ObservableCollection<Pessoa> ListaPessoa { get; } = new();
        public ObservableCollection<Livro> ListaLivro { get; } = new();
        public ObservableCollection<string> ListaDoacao { get; } = new() { "Arroz", "Feijão", "Frango Grelhado", "Salada de Alface", "Ovos Cozidos", "Banana" };

        [ObservableProperty] private bool _etapa1 = true;
        [ObservableProperty] private bool _etapa2;
        [ObservableProperty] private bool _etapa3;
        [ObservableProperty] private bool _etapa4;
        [ObservableProperty] private double _progressValue = 0.25;
        [ObservableProperty] private string _sessao1 = "🔵";
        [ObservableProperty] private string _sessao2 = "⚪";
        [ObservableProperty] private string _sessao3 = "⚪";
        [ObservableProperty] private string _sessao4 = "⚪";
        [ObservableProperty] private string _nomePessoa;
        [ObservableProperty] private string _nomeLivro;
        [ObservableProperty] private DateTime _dataAluguel = DateTime.Now;
        [ObservableProperty] private DateTime _dataDevolucao = DateTime.Now;
        [ObservableProperty] private string _doacao;
        [ObservableProperty] private string _btnAlugarOn = "false";

        public RentBookViewModel(ILivroRepository lr, IAluguelRepository ar, IPessoaRepository pr, INavigationService ns, IDialogService ds)
        {
            _livroRepository = lr; _aluguelRepository = ar; _pessoaRepository = pr; _navigationService = ns; _dialogService = ds;
            CarregarDadosIniciaisCommand.Execute(null);
        }

        [RelayCommand]
        private async Task CarregarDadosIniciais()
        {
            try
            {
                await _pessoaRepository.Init();
                var pessoas = await _pessoaRepository.GetAllPeoplesAsync();
                ListaPessoa.Clear();
                foreach (var p in pessoas) ListaPessoa.Add(p);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", $"Não foi possível carregar as pessoas: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task SelectedPessoa(Pessoa p)
        {
            if (p == null) return;

            try
            {
                App.pessoaSelecionada = p;
                NomePessoa = p.Nome;
                AvancarEtapa(2);

                await _livroRepository.Init();
                var livros = await _livroRepository.GetAllBooksAsync();
                ListaLivro.Clear();
                foreach (var l in livros) ListaLivro.Add(l);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", $"Não foi possível carregar os livros: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private void SelectedLivro(Livro l)
        {
            if (l == null) return;
            App.livroSelecionado = l;
            NomeLivro = l.Titulo;
            AvancarEtapa(3);
        }

        partial void OnDoacaoChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
                AvancarEtapa(4);
        }

        private void AvancarEtapa(int e)
        {
            Etapa1 = e == 1;
            Etapa2 = e == 2;
            Etapa3 = e == 3;
            Etapa4 = e == 4;
            ProgressValue = e * 0.25;
            Sessao1 = e >= 1 ? "🔵" : "⚪";
            Sessao2 = e >= 2 ? "🔵" : "⚪";
            Sessao3 = e >= 3 ? "🔵" : "⚪";
            Sessao4 = e >= 4 ? "🔵" : "⚪";
            BtnAlugarOn = e == 4 ? "true" : "false";
        }

        [RelayCommand]
        private void VoltarEtapa()
        {
            if (Etapa4) AvancarEtapa(3);
            else if (Etapa3) AvancarEtapa(2);
            else if (Etapa2) AvancarEtapa(1);
        }

        [RelayCommand]
        private async Task Alugar()
        {
            try
            {
                if (await _dialogService.ShowConfirmAsync("Aviso", "Confirmar aluguel?", "Sim", "Não"))
                {
                    var novoAluguel = new Aluguel
                    {
                        LivroId = App.livroSelecionado.Id,
                        UsuarioId = App.pessoaSelecionada.Id,
                        DataEmprestimo = DateTime.Now,
                        DataValidade = DataDevolucao,
                        Doacao = Doacao,
                        Devolvido = false,
                        StatusDoacao = false
                    };

                    await _aluguelRepository.AddAluguel(novoAluguel);
                    await _navigationService.GoToAsync("//listPeople/detailPeople");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", $"Não foi possível realizar o aluguel: {ex.Message}", "OK");
            }
        }
    }
}
