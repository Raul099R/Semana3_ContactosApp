using System.Windows.Input;
using ContactosApp.Models;
using Microsoft.Maui.Controls;
using System.ComponentModel;

namespace ContactosApp.ViewModels;

public class DetalleViewModel
{
    public Contacto Contacto { get; }

    public ICommand ExportarCommand { get; }

    public DetalleViewModel(Contacto contacto)
    {
        Contacto = contacto;
        ExportarCommand = new Command(Exportar);
    }

    private async void Exportar()
    {
        try
        {
            var currentWindow = Application.Current?.Windows.FirstOrDefault();
            var currentPage = currentWindow?.Page;

            // 1. Crear contenido para el archivo
            string contenido =
                $"Tipo de Identificación: {Contacto.TipoId}\n" +
                $"Identificación: {Contacto.Identificacion}\n" +
                $"Nombres: {Contacto.Nombres}\n" +
                $"Apellidos: {Contacto.Apellidos}\n" +
                $"Fecha de nacimiento: {Contacto.Fecha:dd/MM/yyyy}\n" +
                $"Correo: {Contacto.Correo}\n" +
                $"Salario: USD {Contacto.Salario:N2}\n" +
                $"Aporte IESS: USD {Contacto.AporteIESS:N2}";

            // 2. Obtener ruta para guardar el archivo (carpeta local)
            string fileName = "contacto_exportado.txt";
            string filePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), fileName);

            // 3. Guardar el archivo
            System.IO.File.WriteAllText(filePath, contenido);

            if (currentPage != null)
            {
                await currentPage.DisplayAlert("Exportar", $"Archivo guardado en:\n{filePath}", "OK");
            }
        }
        catch (Exception ex)
        {
            var currentWindow = Application.Current?.Windows.FirstOrDefault();
            var currentPage = currentWindow?.Page;

            if (currentPage != null)
            {
                await currentPage.DisplayAlert("Error", ex.Message, "OK"); 
            }
        }
    }

}
