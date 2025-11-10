using System;

namespace Ejercicio_1
{
    class Program
    {
        // Para mostrar y testear la clase base (no se puede instanciar Empleado porque es abstracta).
        // Creamos una clase concreta sencilla derivada para comprobar el comportamiento de la clase base.
        class EmpleadoTemporal : Empleado
        {
            public EmpleadoTemporal(string nombre, double salarioBase) : base(nombre, salarioBase) { }

            // Usa la implementación base (salario base)
            public override double CalcularNomina()
            {
                return base.CalcularNomina();
            }

            public override string ToString()
            {
                return $"[Temporal] {base.ToString()}";
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Ejercicio 1 - Prueba de Empleado (clase base y validación)");

            var e1 = new EmpleadoTemporal("Ana Pérez", 1200.50);
            var e2 = new EmpleadoTemporal("Carlos Ruiz", -500.00); // valor negativo => debe quedar 0.0 por validación

            Console.WriteLine(e1.ToString());
            Console.WriteLine($"Nómina mensual: {e1.CalcularNomina():F2}\n");

            Console.WriteLine(e2.ToString());
            Console.WriteLine($"Nómina mensual: {e2.CalcularNomina():F2}\n");

            Console.WriteLine("Pulsa una tecla para terminar...");
            Console.ReadKey();
        }
    }
}