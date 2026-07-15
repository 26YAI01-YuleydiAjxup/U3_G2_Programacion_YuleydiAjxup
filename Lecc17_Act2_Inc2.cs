using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lecc17_Act2_Inc2
{
    internal class Lecc17_Act2_Inc2
    {
        static void Main(string[] args)
        {
            int[,] matrizColumnas = new int[4, 4];

            for (int fila = 0; fila < 4; fila++)
            {
                for (int columna = 0; columna < 4; columna++)
                {
                    // Se suma 1 porque el índice en C# empieza en 0
                    matrizColumnas[fila, columna] = columna + 1;
                }
            }

            Console.WriteLine("Matriz de Columnas:");
            for (int fila = 0; fila < 4; fila++)
            {
                for (int columna = 0; columna < 4; columna++)
                {
                    Console.Write(matrizColumnas[fila, columna] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}