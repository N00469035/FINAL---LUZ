using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Proyecto_001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            Console.Write("Ingresa tu nombre:");
            nombre = Console.ReadLine().ToUpper();

            Console.WriteLine("Bienvenido " + nombre);

            Console.ReadKey();

        }
    }
}
