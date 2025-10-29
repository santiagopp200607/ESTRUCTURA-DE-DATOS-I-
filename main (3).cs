/******************************************************************************

                            Online C# Compiler.
                Code, Compile, Run and Debug C# program online.
Write your code in this editor and press "Run" button to execute it.

*******************************************************************************/

using System;
class HelloWorld {
  static void Main() {
Queue<string>personas = new Queue<string>();
personas.Enqueue("Juan");//Agregar a la fila
personas.Enqueue("Maria");
personas.Enqueue("Pedro");


string atendido = personas.Dequeue(); //Atender al siguiente


Console.WriteLine(atentedido); //Imprime "juan"