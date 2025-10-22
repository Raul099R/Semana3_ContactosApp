namespace ContactosApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Define la página principal, por ejemplo el AppShell o una NavigationPage
            MainPage = new NavigationPage(new Views.ContactoPage());
        }
    }
}
