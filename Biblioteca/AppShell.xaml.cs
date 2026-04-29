namespace Biblioteca
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("home", typeof(Views.Home));
            Routing.RegisterRoute("cadlivro", typeof(Views.CadLivro));
            Routing.RegisterRoute("cadpessoa", typeof(Views.CadPessoa));
            Routing.RegisterRoute("detailPeople", typeof(Views.DetailsPeople));
            Routing.RegisterRoute("detailBook", typeof(Views.DetailsBook));
            //Routing.RegisterRoute("listPeople", typeof(Views.ListOfPeoples));
            Routing.RegisterRoute("listBooks", typeof(Views.ListOfBooks));
            Routing.RegisterRoute("alugarLivro", typeof(Views.RentBook));
        }
    }
}
