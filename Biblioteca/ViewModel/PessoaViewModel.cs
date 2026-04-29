using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Biblioteca.ViewModel
{
    public partial class PessoaViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IPessoaRepository _pessoaBd;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;

        [ObservableProperty] private bool _isMostrarDel;
        [ObservableProperty] private Pessoa _pessoaUI;

        public PessoaViewModel(
            IPessoaRepository pessoaBd, 
            INavigationService navigationService, 
            IDialogService dialogService)
        {
            _pessoaBd = pessoaBd;
            _navigationService = navigationService;
            _dialogService = dialogService;

            if (App.pessoaSelecionada == null)
            {
                PessoaUI = new Pessoa();
                IsMostrarDel = false;
            }
            else
            {
                PessoaUI = App.pessoaSelecionada;
                IsMostrarDel = true;
            }
        }

        [RelayCommand]
        private async Task SalvarPessoa()
        {
            if (!await VerificarCampos()) return;

            await _pessoaBd.Init();

            if (PessoaUI.Id == 0)
                await _pessoaBd.AddPeople(PessoaUI);
            else
                await _pessoaBd.AttPeople(PessoaUI);

            App.pessoaSelecionada = PessoaUI;
            await _navigationService.GoBackAsync();
        }

        [RelayCommand]
        private async Task BotaoExcluir()
        {
            bool resposta = await _dialogService.ShowConfirmAsync("Aviso", "Tem Certeza que deseja excluir?", "Sim", "Não");

            if (resposta)
            {
                await _pessoaBd.Init();
                await _pessoaBd.DelPeople(PessoaUI.Id);
                await _navigationService.GoToAsync("../..");
            }
        }

        private async Task<bool> VerificarCampos()
        {
            if (string.IsNullOrEmpty(PessoaUI.Nome))
            {
                await _dialogService.ShowAlertAsync("Campo Vazio", "Por favor preencha o nome do usuario", "Ok");
                return false;
            }
            // ... as outras validações seguem o mesmo padrão usando _dialogService
            return true;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query) { }
    }
}
