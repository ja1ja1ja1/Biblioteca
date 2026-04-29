using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;
using Biblioteca.Database;
using Biblioteca.ViewModel;
using Biblioteca.Views;
using Biblioteca.Services;
using SQLite;

namespace Biblioteca
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .ConfigureSyncfusionToolkit()
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // --- Configuração do Banco de Dados ---
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "biblioteca.db3");
            builder.Services.AddSingleton(s => new SQLiteAsyncConnection(dbPath));

            // --- Registro dos Serviços (SOLID) ---
            builder.Services.AddSingleton<INavigationService, MauiNavigationService>();
            builder.Services.AddSingleton<IDialogService, MauiDialogService>();
            builder.Services.AddSingleton<IDoacaoService, DoacaoService>();
            builder.Services.AddSingleton<ILivroRepository, LivroBd>();
            builder.Services.AddSingleton<IPessoaRepository, PessoaBd>();
            builder.Services.AddSingleton<IAluguelRepository, AluguelBd>();

            // --- Registro das ViewModels ---
            builder.Services.AddTransient<LivrosViewModel>();
            builder.Services.AddTransient<LivroViewModel>();
            builder.Services.AddTransient<PessoasViewModel>();
            builder.Services.AddTransient<PessoaViewModel>();
            builder.Services.AddTransient<DetailsPeopleViewModel>();
            builder.Services.AddTransient<DetailsBookViewModel>();
            builder.Services.AddTransient<RentBookViewModel>();
            builder.Services.AddTransient<HomeViewModel>();

            // --- Registro das Views ---
            builder.Services.AddTransient<ListOfBooks>();
            builder.Services.AddTransient<CadLivro>();
            builder.Services.AddTransient<ListOfPeoples>();
            builder.Services.AddTransient<CadPessoa>();
            builder.Services.AddTransient<DetailsPeople>();
            builder.Services.AddTransient<DetailsBook>();
            builder.Services.AddTransient<RentBook>();
            builder.Services.AddTransient<ListOfPeoples>();
            builder.Services.AddTransient<Home>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            
            return builder.Build();
        }
    }
}