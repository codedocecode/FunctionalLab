using System;
using System.Collections.Generic;
namespace Level_3_Eventos_y_Patrones { internal class Program { static event Action<string> EventoDemo; static void Main(string[] args) { Console.WriteLine("=== Level_3_Eventos_y_Patrones ===");
        // Misión: Evento simple
        event SimpleDelegate Evento; Evento += msg=>Console.WriteLine(msg); Evento?.Invoke("Evento simple");        // Misión: Evento con handler
        EventoDemo += m=>Console.WriteLine("Handler: "+m); EventoDemo?.Invoke("Evento con handler");        // Misión: Suscribirse y desuscribirse
        EventoDemo += m=>Console.WriteLine("Subscrito"); EventoDemo -= m=>Console.WriteLine("Subscrito");        // Misión: Eventos con delegados
        EventoDemo += m=>Console.WriteLine("Delegado + Evento: "+m); EventoDemo?.Invoke("Disparo");
Console.WriteLine("=== Fin Level_3_Eventos_y_Patrones ==="); } } }
