using System;

namespace Ejercicio_4
{
    // Clase base compartida para el proyecto del Ejercicio 4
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