using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class CadLivro : ContentPage
{
    public CadLivro(LivroViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}
