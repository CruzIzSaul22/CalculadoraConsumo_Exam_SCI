using System;
using System.Collections.Generic;
using System.Text;
using CalculadoraConsumo_Exam_SCI.Models;
using System.ComponentModel;
using System.Windows.Input;



namespace CalculadoraConsumo_Exam_SCI.ViewModels
{
        public class AhorroViewModel : INotifyPropertyChanged
    {
        private string meta;
        private string ahorroActual;
        private string nuevaAportacion;

        private string acumulado;
        private string porcentaje;
        private string categoria;
        private string mensaje;

        public event PropertyChangedEventHandler PropertyChanged;

        public string Meta
        {
            get { return meta; }
            set
            {
                meta = value;
                OnPropertyChanged(nameof(Meta));
            }
        }

        public string AhorroActual
        {
            get { return ahorroActual; }
            set
            {
                ahorroActual = value;
                OnPropertyChanged(nameof(AhorroActual));
            }
        }

        public string NuevaAportacion
        {
            get { return nuevaAportacion; }
            set
            {
                nuevaAportacion = value;
                OnPropertyChanged(nameof(NuevaAportacion));
            }
        }

        public string Acumulado
        {
            get { return acumulado; }
            set
            {
                acumulado = value;
                OnPropertyChanged(nameof(Acumulado));
            }
        }

        public string Porcentaje
        {
            get { return porcentaje; }
            set
            {
                porcentaje = value;
                OnPropertyChanged(nameof(Porcentaje));
            }
        }

        public string Categoria
        {
            get { return categoria; }
            set
            {
                categoria = value;
                OnPropertyChanged(nameof(Categoria));
            }
        }

        public string Mensaje
        {
            get { return mensaje; }
            set
            {
                mensaje = value;
                OnPropertyChanged(nameof(Mensaje));
            }
        }

        public ICommand CalcularCommand { get; }

        public AhorroViewModel()
        {
            Meta = "";
            AhorroActual = "";
            NuevaAportacion = "";

            Acumulado = "";
            Porcentaje = "";
            Categoria = "";
            Mensaje = "";

            CalcularCommand = new Command(Calcular);
        }

        private void Calcular()
        {
           
            Acumulado = "";
            Porcentaje = "";
            Categoria = "";
            Mensaje = "";

            double meta;
            double actual;
            double aportacion;


            if (!double.TryParse(Meta, out meta) ||
                !double.TryParse(AhorroActual, out actual) ||
                !double.TryParse(NuevaAportacion, out aportacion))
            {
                Mensaje = "Ingresa cantidades numéricas válidas.";
                return;
            }

            if (meta <= 0)
            {
                Mensaje = "La meta debe ser mayor que cero.";
                return;
            }

            if (actual < 0 || aportacion < 0)
            {
                Mensaje = "El ahorro y la aportación no pueden ser negativos.";
                return;
            }


            Ahorro ahorro = new Ahorro
            {
                Meta = meta,
                AhorroActual = actual,
                NuevaAportacion = aportacion
            };


            double total = ahorro.CalcularAcumulado();
            double avance = ahorro.CalcularPorcentaje();

        
            if (avance < 25)
            {
                Categoria = "Inicial";
            }
            else if (avance < 50)
            {
                Categoria = "En progreso";
            }
            else if (avance < 100)
            {
                Categoria = "Avanzado";
            }
            else
            {
                Categoria = "Meta cumplida";
            }

     
            Acumulado = total.ToString("F2");
            Porcentaje = avance.ToString("F2") + " %";
        }

        private void OnPropertyChanged(string nombre)
        {
            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nombre));
        }
    }
}


