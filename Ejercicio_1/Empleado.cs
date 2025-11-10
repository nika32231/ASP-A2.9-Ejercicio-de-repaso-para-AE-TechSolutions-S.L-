using System;

namespace Ejercicio_1
{
    // Ejercicio 1: Clase base abstracta Empleado
    public abstract class Empleado
    {
        // Propiedad automática
        public string Nombre { get; set; }

        // Campo privado y propiedad con validación
        private double salarioBase;
        public double SalarioBase
        {
            get => salarioBase;
            set => salarioBase = (value < 0.0) ? 0.0 : value;
        }

        // Constructor
        protected Empleado(string nombre, double salarioBase)
        {
            Nombre = nombre;
            SalarioBase = salarioBase;
        }

        // Método polimórfico: calcula la nómina (por defecto el salario base)
        public virtual double CalcularNomina()
        {
            return SalarioBase;
        }

        // ToString polimórfico
        public override string ToString()
        {
            return $"Nombre: {Nombre}, SalarioBase: {SalarioBase:F2}";
        }
    }
}