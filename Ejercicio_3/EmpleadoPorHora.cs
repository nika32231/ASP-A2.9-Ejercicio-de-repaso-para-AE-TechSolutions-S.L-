using System;

namespace Ejercicio_3
{
    // Ejercicio 3: EmpleadoPorHora
    public class EmpleadoPorHora : Empleado
    {
        private double tarifaHora;
        public double TarifaHora
        {
            get => tarifaHora;
            set => tarifaHora = (value < 0.0) ? 0.0 : value;
        }

        private double horasTrabajadasMes;
        public double HorasTrabajadasMes
        {
            get => horasTrabajadasMes;
            set => horasTrabajadasMes = (value < 0.0) ? 0.0 : value;
        }

        public EmpleadoPorHora(string nombre, double salarioBase, double tarifaHora, double horasTrabajadasMes)
            : base(nombre, salarioBase)
        {
            TarifaHora = tarifaHora;
            HorasTrabajadasMes = horasTrabajadasMes;
        }

        // Nómina mensual = SalarioBase + TarifaHora * HorasTrabajadasMes
        public override double CalcularNomina()
        {
            return SalarioBase + (TarifaHora * HorasTrabajadasMes);
        }

        public override string ToString()
        {
            return $"[PorHora] {base.ToString()}, TarifaHora: {TarifaHora:F2}, HorasMes: {HorasTrabajadasMes:F2}";
        }
    }
}