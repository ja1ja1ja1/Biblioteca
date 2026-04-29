using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class DetailsPeople : ContentPage
{
	public DetailsPeople(DetailsPeopleViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

    private async void Editar(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"cadpessoa");
    }
}
