using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Biblioteca.ViewModel
{
    public partial class LivrosViewModel : ObservableObject
    {
        private readonly ILivroRepository _bd;
        private readonly INavigationService _navigationService;

        [ObservableProperty] private bool _isBusy;
        [ObservableProperty] private string _searchText;
        public ObservableCollection<Livro> Livros { get; } = new();

        public LivrosViewModel(ILivroRepository bd, INavigationService navigationService)
        {
            _bd = bd;
            _navigationService = navigationService;
        }

        public async Task InitializeAsync()
        {
            if (IsBusy) return;
            try
            {
                IsBusy = true;
                await _bd.Init();
                await GetLivros();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erro ao carregar livros: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task BuscarLivros()
        {
            Livros.Clear();
            var resultado = await _bd.Search(SearchText ?? "");
            foreach (var l in resultado) Livros.Add(l);
        }
        [RelayCommand]
        private async Task GetLivros()
        {
            Livros.Clear();
            var lista = await _bd.GetAllBooksAsync();
            foreach (var l in lista) Livros.Add(l);
        }

        [RelayCommand]
        public async Task OnLivroTapped(Livro? livro)
        {
            if (livro == null) return;
            App.livroSelecionado = livro;
            await _navigationService.GoToAsync("detailBook");
        }

        partial void OnSearchTextChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                GetLivrosCommand.Execute(null);
            }
        }

        [RelayCommand]
        private async Task NewBook() => await _navigationService.GoToAsync("cadlivro");
    }
}
