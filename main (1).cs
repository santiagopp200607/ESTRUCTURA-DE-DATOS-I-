/******************************************************************************

                            Online C# Compiler.
                Code, Compile, Run and Debug C# program online.
Write your code in this editor and press "Run" button to execute it.

*******************************************************************************/
using System;

class Program
{
    static void Main()
    {
        // Crear un array multidimensional de 3x3 tipo char
        char[,] tablero = new char[3, 3];

        // Inicializar el tablero con guiones (-)
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                tablero[i, j] = '-';
            }
        }

        // Asignar una 'X' y una 'O' manualmente
        tablero[0, 1] = 'X'; // Jugada 1
        tablero[2, 2] = 'O'; // Jugada 2

        // Mostrar el estado actual del tablero
        Console.WriteLine("Estado actual del tablero:");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(tablero[i, j] + " ");
            }
            Console.WriteLine(); // Salto de línea por fila
        }
    }
}

      

