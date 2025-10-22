using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using ContactosApp.Models;
using ContactosApp.Views;
using Microsoft.Maui.Controls;

namespace ContactosApp.ViewModels
{
    public class ContactoViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<TipoIdentificacion> TiposIdentificacion { get; } =
            new ObservableCollection<TipoIdentificacion>(
                Enum.GetValues(typeof(TipoIdentificacion)).Cast<TipoIdentificacion>());

        private TipoIdentificacion _tipoId;
        public TipoIdentificacion TipoId
        {
            get => _tipoId;
            set
            {
                if (_tipoId != value)
                {
                    _tipoId = value;
                    OnPropertyChanged(nameof(TipoId));
                }
            }
        }

        private string _identificacion;
        public string Identificacion
        {
            get => _identificacion;
            set
            {
                if (_identificacion != value)
                {
                    _identificacion = value;
                    OnPropertyChanged(nameof(Identificacion));
                }
            }
        }

        private string _nombres;
        public string Nombres
        {
            get => _nombres;
            set
            {
                if (_nombres != value)
                {
                    _nombres = value;
                    OnPropertyChanged(nameof(Nombres));
                }
            }
        }

        private string _apellidos;
        public string Apellidos
        {
            get => _apellidos;
            set
            {
                if (_apellidos != value)
                {
                    _apellidos = value;
                    OnPropertyChanged(nameof(Apellidos));
                }
            }
        }

        private DateTime _fecha = DateTime.Today;
        public DateTime Fecha
        {
            get => _fecha;
            set
            {
                if (_fecha != value)
                {
                    _fecha = value;
                    OnPropertyChanged(nameof(Fecha));
                }
            }
        }

        private string _correo;
        public string Correo
        {
            get => _correo;
            set
            {
                if (_correo != value)
                {
                    _correo = value;
                    OnPropertyChanged(nameof(Correo));
                }
            }
        }

        private decimal _salario;
        public decimal Salario
        {
            get => _salario;
            set
            {
                if (_salario != value)
                {
                    _salario = value;
                    OnPropertyChanged(nameof(Salario));
                }
            }
        }

        public ICommand VerDetalleCommand { get; }

        public ContactoViewModel()
        {
            VerDetalleCommand = new Command(OnVerDetalle);
        }

        private async void OnVerDetalle()
        {
            var currentWindow = Application.Current?.Windows.FirstOrDefault();
            var currentPage = currentWindow?.Page;

            if (currentPage == null)
                return;

            if (!Validar())
            {
                await currentPage.DisplayAlert("Error", "Por favor, verifique los datos ingresados.", "OK");
                return;
            }

            var contacto = new Contacto
            {
                TipoId = this.TipoId,
                Identificacion = this.Identificacion,
                Nombres = this.Nombres,
                Apellidos = this.Apellidos,
                Fecha = this.Fecha,
                Correo = this.Correo,
                Salario = this.Salario
            };

            // Navegar a la vista de detalle
            await currentPage.Navigation.PushAsync(new DetallePage(contacto));
        }


        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(Identificacion))
                return false;

            if (TipoId == TipoIdentificacion.CI && Identificacion.Length != 10)
                return false;

            if (TipoId == TipoIdentificacion.RUC && Identificacion.Length != 13)
                return false;

            if (string.IsNullOrWhiteSpace(Nombres) || string.IsNullOrWhiteSpace(Apellidos))
                return false;

            if (string.IsNullOrWhiteSpace(Correo) || !Correo.Contains("@"))
                return false;

            if (Salario <= 0)
                return false;

            return true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
           => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
