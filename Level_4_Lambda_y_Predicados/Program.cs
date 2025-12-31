using System;
using System.Collections.Generic;
namespace Level_4_Lambda_y_Predicados { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_4_Lambda_y_Predicados ===");
        // Misión: Expresión lambda
        Func<int,int> cuadrado = x => x*x; Console.WriteLine(cuadrado(5));        // Misión: Predicate
        Predicate<int> esPar = n => n%2==0; Console.WriteLine(esPar(4));        // Misión: Func
        Func<int,int,int> sumaFunc = (a,b)=>a+b; Console.WriteLine(sumaFunc(3,4));        // Misión: Action
        Action<string> accion = s=>Console.WriteLine("Action: "+s); accion("Hola");        // Misión: Filtrar listas con lambda
        List<int> nums = new(){1,2,3,4,5}; var pares = nums.FindAll(n=>n%2==0); Console.WriteLine(string.Join(",",pares));
Console.WriteLine("=== Fin Level_4_Lambda_y_Predicados ==="); } } }
