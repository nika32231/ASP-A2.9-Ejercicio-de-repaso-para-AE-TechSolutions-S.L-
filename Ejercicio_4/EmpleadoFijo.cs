using System;

namespace Ejercicio_4
{
    public class EmpleadoFijo : Empleado
    {
        private double bonoAnual;
        public double BonoAnual
        {
            get => bonoAnual;
            set => bonoAnual = (value < 0.0) ? 0.0 : value;
        }

        public EmpleadoFijo(string nombre, double salarioBase, double bonoAnual)
            : base(nombre, salarioBase)
        {
            BonoAnual = bonoAnual;
        }

        public override double CalcularNomina()
        {
            return SalarioBase + (BonoAnual / 12.0);
        }

        public override string ToString()
        {
            return $"[Fijo] {base.ToString()}, BonoAnual: {BonoAnual:F2}";
        }
    }
}