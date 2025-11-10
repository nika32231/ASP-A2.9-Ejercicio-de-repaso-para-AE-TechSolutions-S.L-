using System;

namespace Ejercicio_2
{
    // Misma clase base que en el ejercicio 1 (se repite dentro del proyecto del ejercicio 2)
    public abstract class Empleado
    {
        public string Nombre { get; set; }

        private double salarioBase;
        public double SalarioBase
        {
            get => salarioBase;
            set => salarioBase = (value < 0.0) ? 0.0 : value;
        }

        protected Empleado(string nombre, double salarioBase)
        {
            Nombre = nombre;
            SalarioBase = salarioBase;
        }

        public virtual double CalcularNomina()
        {
            return SalarioBase;
        }

        public override string ToString()
        {
            return $"Nombre: {Nombre}, SalarioBase: {SalarioBase:F2}";
        }
    }
}