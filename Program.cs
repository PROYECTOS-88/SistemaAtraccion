using System;
using System.Collections.Generic;

namespace SistemaAtraccion
{
    // Clase para representar a los usuarios del sistema
    public class Persona
    {
        public string Nombre { get; set; } = string.Empty;
    }

    // Clase que implementa la lógica de la cola (Estructura de Datos)
    public class Atraccion
    {
        private Queue<Persona> colaEspera = new Queue<Persona>();
        private const int MaxAsientos = 30;
    
        public void AgregarPersona(string nombre)
        {
            if (colaEspera.Count < MaxAsientos)
            {
                colaEspera.Enqueue(new Persona { Nombre = nombre });
                Console.WriteLine($"[Éxito] {nombre} ha ingresado a la fila.");
            }
            else
            {
                Console.WriteLine("[Error] La atracción ha alcanzado el límite de 30 asientos.");
            }
        }

        public void AtenderSiguiente()
        {
            if (colaEspera.Count > 0)
            {
                Persona p = colaEspera.Dequeue();
                Console.WriteLine($"[Proceso] Subiendo a la atracción: {p.Nombre}");
            }
            else
            {
                Console.WriteLine("[Aviso] No hay personas esperando.");
            }
        }

        public void MostrarReporteria()
        {
            Console.WriteLine($"\n--- Estado Actual: {colaEspera.Count} personas en espera ---");
            foreach (var p in colaEspera)
            {
                Console.WriteLine($"Usuario: {p.Nombre}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Atraccion juego = new Atraccion();

            // Ejemplo de uso
            juego.AgregarPersona("Ana");
            juego.AgregarPersona("Luis");
            juego.MostrarReporteria();
            juego.AtenderSiguiente();
            juego.MostrarReporteria();
        }
    }
}