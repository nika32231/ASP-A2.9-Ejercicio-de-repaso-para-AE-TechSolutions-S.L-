using System;
using System.Collections.Generic;
using System.Globalization;

namespace Ejercicio_4
{
    class Program
    {
        static void Main(string[] args)
        {
            // Asegurar punto decimal en entrada (opcional, según cultura)
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            var empleados = new List<Empleado>();
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("HRSystem - Menú");
                Console.WriteLine("1) Contratar Empleado");
                Console.WriteLine("2) Ver Nóminas Individuales");
                Console.WriteLine("3) Calcular Coste Total de Nóminas");
                Console.WriteLine("4) Salir");
                Console.Write("Elige una opción: ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ContratarEmpleado(empleados);
                        break;
                    case "2":
                        VerNominas(empleados);
                        break;
                    case "3":
                        CalcularCosteTotal(empleados);
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Pulsa tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ContratarEmpleado(List<Empleado> empleados)
        {
            Console.Clear();
            Console.WriteLine("Contratar Empleado");
            Console.WriteLine("Tipos:");
            Console.WriteLine("1) Empleado Base");
            Console.WriteLine("2) Empleado Fijo");
            Console.WriteLine("3) Empleado Por Hora");
            Console.Write("Selecciona tipo: ");
            var tipo = Console.ReadLine();

            Console.Write("Nombre: ");
            var nombre = Console.ReadLine();

            double salarioBase = LeerDouble("Salario base mensual: ");

            switch (tipo)
            {
                case "1":
                    // Empleado base concreto: lo instanciamos con una pequeña clase interna usando EmpleadoBase
                    var empBase = new EmpleadoBase(nombre, salarioBase);
                    empleados.Add(empBase);
                    Console.WriteLine("Empleado Base contratado.");
                    break;
                case "2":
                    double bono = LeerDouble("Bono anual: ");
                    var empFijo = new EmpleadoFijo(nombre, salarioBase, bono);
                    empleados.Add(empFijo);
                    Console.WriteLine("Empleado Fijo contratado.");
                    break;
                case "3":
                    double tarifa = LeerDouble("Tarifa por hora: ");
                    double horas = LeerDouble("Horas trabajadas en el mes: ");
                    var empHora = new EmpleadoPorHora(nombre, salarioBase, tarifa, horas);
                    empleados.Add(empHora);
                    Console.WriteLine("Empleado Por Hora contratado.");
                    break;
                default:
                    Console.WriteLine("Tipo no válido.");
                    break;
            }

            Console.WriteLine("Pulsa una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void VerNominas(List<Empleado> empleados)
        {
            Console.Clear();
            Console.WriteLine("Nóminas individuales:");

            if (empleados.Count == 0)
            {
                Console.WriteLine("[No hay empleados contratados]");
            }
            else
            {
                int i = 1;
                foreach (var e in empleados)
                {
                    Console.WriteLine($"--- Empleado #{i} ---");
                    Console.WriteLine(e.ToString());
                    Console.WriteLine($"Nómina mensual: {e.CalcularNomina():F2}\n");
                    i++;
                }
            }

            Console.WriteLine("Pulsa una tecla para volver al menú...");
            Console.ReadKey();
        }

        static void CalcularCosteTotal(List<Empleado> empleados)
        {
            Console.Clear();
            double total = 0.0;
            foreach (var e in empleados)
            {
                total += e.CalcularNomina();
            }

            Console.WriteLine($"Coste total mensual de nóminas: {total:F2}");
            Console.WriteLine("Pulsa una tecla para volver al menú...");
            Console.ReadKey();
        }

        // Método utilitario para leer doubles con validación mínima.
        static double LeerDouble(string prompt)
        {
            double valor;
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out valor))
                {
                    // Si es negativo, lo dejamos: la propiedad del objeto lo normalizará a 0.0.
                    return valor;
                }
                Console.WriteLine("Valor no válido. Inténtalo de nuevo (usa punto para decimales).");
            }
        }

        // Clase concreta para representar Empleado Base en la colección (hereda de Empleado)
        class EmpleadoBase : Empleado
        {
            public EmpleadoBase(string nombre, double salarioBase) : base(nombre, salarioBase) { }

            public override double CalcularNomina()
            {
                return base.CalcularNomina();
            }

            public override string ToString()
            {
                return $"[Base] {base.ToString()}";
            }
        }
    }
}