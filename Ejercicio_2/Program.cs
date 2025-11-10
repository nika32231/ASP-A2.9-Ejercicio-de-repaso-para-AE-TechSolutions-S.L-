using System;

namespace Ejercicio_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ejercicio 2 - Prueba EmpleadoFijo");

            var ef1 = new EmpleadoFijo("Lucía Gómez", 1800.00, 2400.00);
            var ef2 = new EmpleadoFijo("Miguel Soto", 1500.00, -300.00); // bono negativo => 0.0

            Console.WriteLine(ef1.ToString());
            Console.WriteLine($"Nómina mensual: {ef1.CalcularNomina():F2}\n");

            Console.WriteLine(ef2.ToString());
            Console.WriteLine($"Nómina mensual: {ef2.CalcularNomina():F2}\n");

            Console.WriteLine("Pulsa una tecla para terminar...");
            Console.ReadKey();
        }
    }
}