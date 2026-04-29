using Biblioteca.ViewModel;

namespace Biblioteca.Views;

public partial class ListOfBooks : ContentPage
{
    private readonly LivrosViewModel _viewModel;

    public ListOfBooks(LivrosViewModel viewModel)
    {
        InitializeComponent();
        
        // Recebemos a ViewModel pronta via Injeção de Dependência!
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        // Chamamos a inicialização que busca os dados no banco
        await _viewModel.InitializeAsync();
    }

    private async void BtnAddBook_Clicked(object sender, EventArgs e)
    {
        // No futuro, podemos mover essa navegação também para a ViewModel para ficar 100% MVVM!
        await Shell.Current.GoToAsync("cadlivro");
    }
}