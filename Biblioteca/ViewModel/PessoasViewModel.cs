using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Biblioteca.ViewModel
{
    public partial class PessoasViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IPessoaRepository _pessoaBd;
        private readonly INavigationService _navigationService;

        public ObservableCollection<Pessoa> ListPessoa { get; } = new();
        
        [ObservableProperty]
        private string _searchText;
        
        partial void OnSearchTextChanged(string value)
        {
            if(string.IsNullOrEmpty(value))
            {
                LoadPessoasCommand.Execute(null);
                return;
            }
            BuscarPessoasCommand.Execute(null);
        }

        public PessoasViewModel(IPessoaRepository pessoaBd, INavigationService navigationService)
        {
            _pessoaBd = pessoaBd;
            _navigationService = navigationService;
            App.pessoaSelecionada = null;
            LoadPessoasCommand.Execute(null);
        }

        [RelayCommand]
        public async Task BuscarPessoas()
        {
            ListPessoa.Clear();
            var pessoas = await _pessoaBd.Search(SearchText ?? "");
            foreach(var p in pessoas) ListPessoa.Add(p);
        }

        [RelayCommand]
        public async Task LoadPessoas()
        {
            ListPessoa.Clear();
            var pessoas = await _pessoaBd.GetAllPeoplesAsync();
            foreach (var p in pessoas) ListPessoa.Add(p);
        }

        [RelayCommand]
        public async Task SelectedMember(Pessoa pessoa)
        {
            if(pessoa == null) return;
            App.pessoaSelecionada = pessoa;
            await _navigationService.GoToAsync("detailPeople");
        }

        [RelayCommand]
        public async Task NewMember()
        {
            await _navigationService.GoToAsync("cadpessoa");
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query) { }
    }
}
