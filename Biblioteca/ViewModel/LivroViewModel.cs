using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Biblioteca.ViewModel
{
    public partial class LivroViewModel : ObservableObject
    {
        private readonly ILivroRepository _bd;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;
        private Livro _livroUI;

        [ObservableProperty] private bool _btnDel;
        [ObservableProperty] private string _titulo;
        [ObservableProperty] private string _autor;
        [ObservableProperty] private string _genero;
        [ObservableProperty] private string _imagemPath;
        [ObservableProperty] private int _quantidade = 1;
        [ObservableProperty] private double _preco;
        [ObservableProperty] private string _descricao;

        public ObservableCollection<string> Generos { get; } = new();

        public LivroViewModel(ILivroRepository bd, INavigationService navigationService, IDialogService dialogService)
        {
            _bd = bd;
            _navigationService = navigationService;
            _dialogService = dialogService;
            
            var listaGeneros = new List<string> { "Ação", "Aventura", "Ficção Científica", "Fantasia", "Romance", "Terror", "Mistério" };
            foreach (var g in listaGeneros) Generos.Add(g);

            if (App.livroSelecionado != null)
            {
                _livroUI = App.livroSelecionado;
                BtnDel = true;
                Titulo = _livroUI.Titulo;
                Autor = _livroUI.Autor;
                Genero = _livroUI.Genero;
                ImagemPath = _livroUI.Imagem;
                Quantidade = _livroUI.Quantidade;
                Preco = _livroUI.Preco;
                Descricao = _livroUI.Descricao;
            }
            else
            {
                _livroUI = new Livro();
                BtnDel = false;
            }
        }

        [RelayCommand] private void DiminuirQtd() { if (Quantidade > 0) Quantidade--; }
        [RelayCommand] private void AumentarQtd() { if (Quantidade < 999) Quantidade++; }

        [RelayCommand]
        private async Task AdicionarCapa()
        {
            try
            {
                var resultado = await MediaPicker.PickPhotoAsync(new MediaPickerOptions { Title = "Escolha uma imagem" });
                if (resultado != null) ImagemPath = resultado.FullPath;
            }
            catch (Exception ex) { Debug.WriteLine($"Erro: {ex.Message}"); }
        }

        [RelayCommand]
        private async Task SalvarLivro()
        {
            await _bd.Init();
            _livroUI.Titulo = Titulo;
            _livroUI.Autor = Autor;
            _livroUI.Genero = Genero;
            _livroUI.Imagem = ImagemPath;
            _livroUI.Quantidade = Quantidade;
            _livroUI.Preco = Preco;
            _livroUI.Descricao = Descricao;

            if (_livroUI.Id == 0)
            {
                _livroUI.Recebido = DateTime.Now;
                await _bd.AddLivro(_livroUI);
            }
            else await _bd.AttLivro(_livroUI);

            await _navigationService.GoBackAsync();
        }

        [RelayCommand]
        private async Task ExcluirLivro()
        {
            if (_livroUI.Id == 0) return;
            bool confirmar = await _dialogService.ShowConfirmAsync("Confirmação", "Deseja excluir este livro?", "Sim", "Não");
            if (confirmar)
            {
                await _bd.Init();
                await _bd.DelLivro(_livroUI);
                await _navigationService.GoBackAsync();
            }
        }
    }
}
