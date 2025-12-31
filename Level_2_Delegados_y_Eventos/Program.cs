using System;
using System.Collections.Generic;
namespace Level_2_Delegados_y_Eventos { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_2_Delegados_y_Eventos ===");
        // Misión: Delegado simple
        delegate void SimpleDelegate(string msg); SimpleDelegate del = m => Console.WriteLine(m); del("Hola delegado");        // Misión: Delegado genérico
        delegate T GenericDelegate<T>(T input); GenericDelegate<int> doble = n => n*2; Console.WriteLine(doble(7));        // Misión: Asignar delegado a método
        void Saludar(string msg){Console.WriteLine(msg);} SimpleDelegate del2 = Saludar; del2("Hola desde método");        // Misión: Invocar delegado
        SimpleDelegate del3 = m => Console.WriteLine("Invocando: "+m); del3("Test");
Console.WriteLine("=== Fin Level_2_Delegados_y_Eventos ==="); } } }
