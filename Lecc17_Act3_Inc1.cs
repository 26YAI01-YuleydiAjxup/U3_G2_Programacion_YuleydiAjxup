using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecc17_Act3_Inc1
{
    internal class Lecc17_Act3_Inc1
    {
        static void Main(string[] args)
        {
            int[,] tabla = new int[4, 3];

            for (int fila = 0; fila < 4; fila++)
            {
                int suma = 0;
                for (int columna = 0; columna < 3; columna++)
                {
                    Console.WriteLine("Ingrese un número:");
                    int num = int.Parse(Console.ReadLine());
                    tabla[fila, columna] = num;
                    suma += num;
                }
                Console.WriteLine($"La suma de la fila {fila + 1} es: {suma}");
            }
        }
    }
}
