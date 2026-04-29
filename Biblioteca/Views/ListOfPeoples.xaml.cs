using Biblioteca.Database;
using Biblioteca.Model;
using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class ListOfPeoples : ContentPage
{
    public ListOfPeoples(PessoasViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
	protected override void OnAppearing()
	{
		base.OnAppearing();
    }
}