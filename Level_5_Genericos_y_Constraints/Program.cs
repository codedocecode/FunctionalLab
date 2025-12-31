using System;
using System.Collections.Generic;
namespace Level_5_Genericos_y_Constraints { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_5_Genericos_y_Constraints ===");
        // Misión: Método genérico
        static void Imprimir<T>(T val){Console.WriteLine(val);} Imprimir(42); Imprimir("Hola");        // Misión: Clase genérica
        class Caja<T>{public T Valor; public Caja(T v){Valor=v;}} var c=new Caja<int>(10); Console.WriteLine(c.Valor);        // Misión: Constraint class
        static void Mostrar<T>(T obj) where T: class{Console.WriteLine(obj);} Mostrar("Hola");        // Misión: Constraint struct
        static void MostrarVal<T>(T val) where T: struct{Console.WriteLine(val);} MostrarVal(5);        // Misión: Delegado genérico con constraints
        delegate T DelGen<T>(T input) where T: struct; DelGen<int> doble=n=>n*2; Console.WriteLine(doble(5));
Console.WriteLine("=== Fin Level_5_Genericos_y_Constraints ==="); } } }
