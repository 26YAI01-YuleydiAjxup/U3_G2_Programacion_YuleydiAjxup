using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecc17_Act3_Inc2
{
    internal class Lecc17_Act3_Inc2
    {
        static void Main(string[] args)
        {
            int[,] tabla = new int[4, 4];
            int mayorr, x = 0, yy = 0;

            // Llenado de la matriz
            for (int fila = 0; fila < 4; fila++)
            {
                for (int columna = 0; columna < 4; columna++)
                {
                    Console.WriteLine("Ingrese un número:");
                    tabla[fila, columna] = int.Parse(Console.ReadLine());
                }
            }

            // Búsqueda del mayor
            mayorr = tabla[0, 0];
            for (int fila = 0; fila < 4; fila++)
            {
                for (int columna = 0; columna < 4; columna++)
                {
                    if (tabla[fila, columna] > mayorr)
                    {
                        mayorr = tabla[fila, columna];
                        x = fila;
                        yy = columna;
                    }
                }
            }

            Console.WriteLine($"El número mayor es: {mayorr}");
            // Se suma 1 para mostrar la posición en formato humano (1-4)
            Console.WriteLine($"Está en la fila {x + 1}");
            Console.WriteLine($"Y en la columna {yy + 1}");
        }
    }
    
}
