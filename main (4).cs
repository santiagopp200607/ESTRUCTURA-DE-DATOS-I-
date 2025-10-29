/******************************************************************************

                            Online C# Compiler.
                Code, Compile, Run and Debug C# program online.
Write your code in this editor and press "Run" button to execute it.

*******************************************************************************/

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear una cola de enteros
        Queue<int> miCola = new Queue<int>();

        // Agregar elementos a la cola
        miCola.Enqueue(1);
        miCola.Enqueue(2);
        miCola.Enqueue(3);

        // Acceder al primer elemento de la cola sin eliminarlo
        int primerElemento = miCola.Peek();
        Console.WriteLine("Primer elemento de la cola: " + primerElemento);

        // Eliminar y mostrar los elementos de la cola
        Console.WriteLine("Elementos eliminados de la cola:");
        while (miCola.Count > 0)
        {
            int elemento = miCola.Dequeue();
            Console.WriteLine(elemento);
}
    }
}