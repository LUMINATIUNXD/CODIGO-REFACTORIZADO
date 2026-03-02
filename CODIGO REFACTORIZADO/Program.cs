using System;
using System.Collections.Generic;

namespace CODIGO_REFACTORIZADO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa la cantidad de personas a clasificar: ");
            int cantidad = int.Parse(Console.ReadLine());

            // Listas para almacenar los datos
            List<string> nombresMayores = new List<string>();
            List<int> edadesMayores = new List<int>();
            List<string> nombresMenores = new List<string>();
            List<int> edadesMenores = new List<int>();

            for (int i = 1; i <= cantidad; i++)
            {
                Console.WriteLine($"\nDatos de la persona {i}:");
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Edad: ");
                int edad = int.Parse(Console.ReadLine());

                // USO DE FUNCIÓN: Determina si es mayor de edad (bool)
                if (EsMayorDeEdad(edad))
                {
                    nombresMayores.Add(nombre);
                    edadesMayores.Add(edad);
                }
                else
                {
                    nombresMenores.Add(nombre);
                    edadesMenores.Add(edad);
                }
            }

            // USO DE PROCEDIMIENTOS: Imprimen los resultados
            MostrarResultados("Personas Mayores de Edad", nombresMayores, edadesMayores);
            MostrarResultados("Personas Menores de Edad", nombresMenores, edadesMenores);

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        // --- 1. FUNCIÓN (Retorna un valor booleano) ---
        static bool EsMayorDeEdad(int edad)
        {
            return edad >= 18;
        }

        // --- 2. PROCEDIMIENTO (Uso de void, no retorna nada) ---
        static void MostrarResultados(string titulo, List<string> nombres, List<int> edades)
        {
            Console.WriteLine($"\n------ {titulo} ------");
            if (nombres.Count == 0)
            {
                Console.WriteLine("No hay registros en esta categoría.");
            }
            else
            {
                for (int i = 0; i < nombres.Count; i++)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }
        }
    }
}