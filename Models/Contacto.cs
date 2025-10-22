using System;

namespace ContactosApp.Models
{
    public class Contacto
    {
        public TipoIdentificacion TipoId { get; set; }
        public string Identificacion { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public DateTime Fecha { get; set; }
        public string Correo { get; set; }
        public decimal Salario { get; set; }
        public decimal AporteIESS => Salario * 0.0945m; // Ejemplo cálculo aporte IESS
    }
}
