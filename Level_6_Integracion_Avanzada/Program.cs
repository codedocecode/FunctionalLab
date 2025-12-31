using System;
using System.Collections.Generic;
namespace Level_6_Integracion_Avanzada { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_6_Integracion_Avanzada ===");
        // Misión: Combinar funciones puras y no puras
        Func<int,int,int> sumaPura=(a,b)=>a+b; int estado=0; Action<int> sumarEstado=x=>estado+=x; sumarEstado(sumaPura(2,3)); Console.WriteLine(estado);        // Misión: Usar delegados y eventos juntos
        delegate void D(string msg); event D Ev; Ev+=m=>Console.WriteLine("Evento+Delegado: "+m); Ev?.Invoke("Test");        // Misión: Pipeline con Func y Predicate
        List<int> nums=new(){1,2,3,4,5,6}; Predicate<int> esPar=n=>n%2==0; Func<int,int> doble=n=>n*2; var r=nums.FindAll(esPar).ConvertAll(doble); Console.WriteLine(string.Join(",",r));        // Misión: Aplicar genéricos y constraints
        class Caja<T>{public T Valor; public Caja(T v){Valor=v;}} var c=new Caja<int>(5); Console.WriteLine(c.Valor);        // Misión: Mini proyecto integrador
        Console.WriteLine("Implementa un pequeño pipeline usando funciones, lambda, delegados y eventos.");
Console.WriteLine("=== Fin Level_6_Integracion_Avanzada ==="); } } }
