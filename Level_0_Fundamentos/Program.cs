using System;
using System.Collections.Generic;
namespace Level_0_Fundamentos { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_0_Fundamentos ===");
        // Misión: Hola mundo en C#
        Console.WriteLine("Hola mundo!");        // Misión: Variables y tipos
        int numero = 10; string texto = "Hola"; Console.WriteLine(numero + " " + texto);        // Misión: Métodos simples
        static void Saludar() { Console.WriteLine("Hola desde método"); } Saludar();        // Misión: Ejecución de código en Main
        Console.WriteLine("Código ejecutando en Main");
Console.WriteLine("=== Fin Level_0_Fundamentos ==="); } } }
