using Biblioteca.Database;
using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class CadPessoa : ContentPage
{
    public CadPessoa(PessoaViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
	protected override async void OnAppearing()
	{
		base.OnAppearing();
	}

    
	
}