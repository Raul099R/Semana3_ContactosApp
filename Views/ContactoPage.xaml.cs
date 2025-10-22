using ContactosApp.ViewModels;

namespace ContactosApp.Views
{
    public partial class ContactoPage : ContentPage
    {
        public ContactoPage()
        {
            InitializeComponent();

            // Asignar el ViewModel a la página
            BindingContext = new ContactoViewModel();
        }
    }
}
