using System;
using System.Collections.Generic;
using System.Text;

namespace CalculadoraConsumo_Exam_SCI.Models
{
    public class Ahorro
    {
        public double Meta { get; set; }
        public double AhorroActual { get; set; }
        public double NuevaAportacion { get; set; }

        public double CalcularAcumulado()
        {
            return AhorroActual + NuevaAportacion;
        }

        public double CalcularPorcentaje()
        {
            return (CalcularAcumulado() / Meta) * 100;
        }
    }
}

