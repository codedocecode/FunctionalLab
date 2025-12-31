using System;
using System.Collections.Generic;
namespace Level_1_Funciones_Basicas { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_1_Funciones_Basicas ===");
        // Misión: Función pura
        Func<int,int,int> suma = (a,b) => a+b; Console.WriteLine(suma(2,3));        // Misión: Función no pura
        int estado = 0; Action<int> sumarEstado = x => { estado += x; }; sumarEstado(5); Console.WriteLine(estado);        // Misión: Función de primera clase
        Func<Func<int,int>, int, int> aplicar = (f,x) => f(x); int r = aplicar(y => y*2,10); Console.WriteLine(r);        // Misión: Función de orden superior
        static int OrdenSuperior(Func<int,int,int> f,int a,int b) { return f(a,b); } int res = OrdenSuperior((x,y)=>x*y,3,4); Console.WriteLine(res);
Console.WriteLine("=== Fin Level_1_Funciones_Basicas ==="); } } }
