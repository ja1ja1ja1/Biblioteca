using Biblioteca.Model;
using SQLite;

namespace Biblioteca
{
    public partial class App : Application
    {
        public static Pessoa pessoaSelecionada;
        public static Livro livroSelecionado;
        public App()
        {
            InitializeComponent();
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "biblioteca.db3");
            Helpers.conn = new SQLiteAsyncConnection(dbPath);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
            window.Width = 400;
            
            return window;
        }
    }
}