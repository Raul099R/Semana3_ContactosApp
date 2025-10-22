using ContactosApp.Models;       // <--- Aquí importas Contacto
using ContactosApp.ViewModels;

namespace ContactosApp.Views
{
    public partial class DetallePage : ContentPage
    {
        public DetallePage(Contacto contacto)
        {
            InitializeComponent();
            BindingContext = new DetalleViewModel(contacto);
        }
    }
}
