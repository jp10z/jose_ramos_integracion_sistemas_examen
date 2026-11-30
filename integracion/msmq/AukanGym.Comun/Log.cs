using System;
using System.Text;

namespace AukanGym.Comun
{
    public static class Log
    {
        private static readonly object Candado = new object();

        static Log()
        {
            try { Console.OutputEncoding = new UTF8Encoding(false); } catch { }
        }

        public static void Info(string mensaje)  { Escribir("INFO ", mensaje, ConsoleColor.Gray); }
        public static void Ok(string mensaje)    { Escribir("OK   ", mensaje, ConsoleColor.Green); }
        public static void Aviso(string mensaje) { Escribir("AVISO", mensaje, ConsoleColor.Yellow); }
        public static void Error(string mensaje) { Escribir("ERROR", mensaje, ConsoleColor.Red); }

        private static void Escribir(string nivel, string mensaje, ConsoleColor color)
        {
            lock (Candado)
            {
                var anterior = Console.ForegroundColor;
                Console.ForegroundColor = color;
                Console.WriteLine("{0:HH:mm:ss.fff} {1} {2}", DateTime.Now, nivel, mensaje);
                Console.ForegroundColor = anterior;
            }
        }
    }
}
