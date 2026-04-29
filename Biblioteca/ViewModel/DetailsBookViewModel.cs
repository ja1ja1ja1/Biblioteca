using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Biblioteca.ViewModel
{
    public partial class DetailsBookViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _titulo;
        [ObservableProperty]
        private string _autor;
        [ObservableProperty]
        private string _genero;
        [ObservableProperty]
        private string _descricao;
        [ObservableProperty]
        private string _imagem;
        [ObservableProperty]
        private int _quantidade;
        [ObservableProperty]
        private string _preco;

        INavigationService _navigationService;

        public DetailsBookViewModel(INavigationService ns)
        {
            Livro livro = App.livroSelecionado;
            _navigationService = ns;
            Titulo = livro.Titulo;
            Autor = livro.Autor;
            Genero = livro.Genero;
            Imagem = livro.Imagem;
            Quantidade = livro.Quantidade;
            Preco = livro.Preco.ToString("C");
            Descricao = livro.Descricao;

        }
        [RelayCommand]
        private async Task BtnEditar()
        {
            await _navigationService.GoToAsync("cadlivro");
        }
        [RelayCommand]
        private async Task BtnAlugar()
        {
            await _navigationService.GoToAsync("alugarLivro");
        }
    }
}
