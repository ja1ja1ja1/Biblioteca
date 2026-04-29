using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class RentBook : ContentPage
{
	public RentBook(RentBookViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}
