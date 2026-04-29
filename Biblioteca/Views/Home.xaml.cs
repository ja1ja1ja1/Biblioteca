using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class Home : ContentPage
{
	public Home(HomeViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}

}