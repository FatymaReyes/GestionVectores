using System;

namespace GeneracionVectores
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Generador de Vectores en Tiempo de Ejecución ===");

            Console.Write("Por favor, ingrese el tamaño del vector que desea crear: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int tamano) && tamano > 0)
            {
             
                int[] miVector = new int[tamano];

                Console.WriteLine($"\n-> Se ha reservado memoria para {tamano} elementos.");

                Random rnd = new Random();
                for (int i = 0; i < miVector.Length; i++)
                {
                    miVector[i] = rnd.Next(1, 100); 
                }

                Console.WriteLine("\nVector generado:");
                Console.Write("[ ");
                foreach (int numero in miVector)
                {
                    Console.Write(numero + " ");
                }
                Console.WriteLine("]");
            }
            else
            {
                Console.WriteLine("Error: Por favor ingrese un número entero válido mayor a 0.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}