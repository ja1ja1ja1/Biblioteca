using Biblioteca.Database;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.ViewModel
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly IAluguelRepository _aluguelRepository;
        private readonly ILivroRepository _livroRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;


        [ObservableProperty]
        private int totalLivros;
        [ObservableProperty]
        private int totalMembros;
        [ObservableProperty]
        private int totalAlugueis;
        [ObservableProperty]
        private int totalAtrasos;

        public HomeViewModel(IAluguelRepository aluguelRepository, ILivroRepository livroRepository, IPessoaRepository pessoaRepository, INavigationService navigationService, IDialogService dialogService)
        {
            _aluguelRepository = aluguelRepository;
            _livroRepository = livroRepository;
            _pessoaRepository = pessoaRepository;
            _navigationService = navigationService;
            _dialogService = dialogService;

            // Simulação de dados para exibição 
            AtualizarDadosCommand.Execute(null);
        }
        [RelayCommand]
        private async Task AtualizarDados()
        {
            try
            {
                await _livroRepository.Init();
                await _pessoaRepository.Init();
                await _aluguelRepository.Init();

                TotalLivros = (await _livroRepository.GetAllBooksAsync()).Count;
                TotalMembros = (await _pessoaRepository.GetAllPeoplesAsync()).Count;
                var alugueis = await _aluguelRepository.GetAllAlugueisAsync();
                TotalAlugueis = alugueis.Count;
                TotalAtrasos = alugueis.Count(a => a.DataDevolucao < DateTime.Now);
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Erro", $"Não foi possível carregar os dados: {ex.Message}", "OK");
            }
        }
        [RelayCommand]
        public async Task NewRent()
        {
            await _navigationService.GoToAsync("alugarLivro");
        }
        [RelayCommand]
        public async Task NewPeople()
        {
            await _navigationService.GoToAsync("cadpessoa");
        }
        [RelayCommand]
        public async Task NewBook()
        {
            await _navigationService.GoToAsync("cadlivro");
        }
    }
}