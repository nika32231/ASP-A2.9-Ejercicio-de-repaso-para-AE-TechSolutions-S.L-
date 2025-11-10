using System;

namespace Ejercicio_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ejercicio 3 - Prueba EmpleadoPorHora");

            var eh1 = new EmpleadoPorHora("Sofía Martínez", 300.00, 15.50, 120);
            var eh2 = new EmpleadoPorHora("Pedro López", 300.00, -20.0, -10); // negativos => 0.0

            Console.WriteLine(eh1.ToString());
            Console.WriteLine($"Nómina mensual: {eh1.CalcularNomina():F2}\n");

            Console.WriteLine(eh2.ToString());
            Console.WriteLine($"Nómina mensual: {eh2.CalcularNomina():F2}\n");

            Console.WriteLine("Pulsa una tecla para terminar...");
            Console.ReadKey();
        }
    }
}