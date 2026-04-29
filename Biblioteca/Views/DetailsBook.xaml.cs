using Biblioteca.Model;
using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class DetailsBook : ContentPage
{
    Livro livro;
	public DetailsBook(DetailsBookViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
    }

    
}