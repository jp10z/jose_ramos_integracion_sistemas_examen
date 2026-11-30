using System;
using System.Messaging;
using System.Threading;

namespace AukanGym.Comun
{
    public class MensajeMsmq
    {
        public string Cuerpo { get; set; }
        public string Etiqueta { get; set; }
        public DateTime FechaEnvio { get; set; }
    }

    public class ErrorTransitorioException : Exception
    {
        public ErrorTransitorioException(string mensaje, Exception causa) : base(mensaje, causa) { }
    }

    public static class Msmq
    {
        public static string Ruta(string cola)
        {
            return @".\private$\" + cola;
        }

        public static MessageQueue Abrir(string cola)
        {
            return new MessageQueue(Ruta(cola)) { Formatter = new ActiveXMessageFormatter() };
        }

        public static void Enviar(string cola, string cuerpo, string etiqueta, MessageQueueTransaction tx)
        {
            using (var q = Abrir(cola))
            {
                var mensaje = new Message(cuerpo, new ActiveXMessageFormatter())
                {
                    Recoverable = true,
                    Label = Recortar(etiqueta, 120)
                };
                q.Send(mensaje, tx);
            }
        }

        public static void Enviar(string cola, string cuerpo, string etiqueta)
        {
            using (var tx = new MessageQueueTransaction())
            {
                tx.Begin();
                try
                {
                    Enviar(cola, cuerpo, etiqueta, tx);
                    tx.Commit();
                }
                catch
                {
                    tx.Abort();
                    throw;
                }
            }
        }

        public static void Escuchar(string cola, Action<MensajeMsmq, MessageQueueTransaction> procesar, CancellationToken ct)
        {
            using (var q = Abrir(cola))
            {
                q.MessageReadPropertyFilter.SentTime = true;
                Log.Info("Escuchando " + q.Path + " (Ctrl+C para salir)");

                while (!ct.IsCancellationRequested)
                {
                    using (var tx = new MessageQueueTransaction())
                    {
                        tx.Begin();
                        Message m;
                        try
                        {
                            m = q.Receive(TimeSpan.FromSeconds(1), tx);
                        }
                        catch (MessageQueueException e) when (e.MessageQueueErrorCode == MessageQueueErrorCode.IOTimeout)
                        {
                            tx.Abort();
                            continue;
                        }

                        var recibido = new MensajeMsmq { Etiqueta = m.Label, FechaEnvio = m.SentTime };
                        try
                        {
                            recibido.Cuerpo = (string)m.Body;
                            procesar(recibido, tx);
                            tx.Commit();
                        }
                        catch (ErrorTransitorioException e)
                        {
                            tx.Abort();
                            Log.Error(e.Message + " -> el mensaje vuelve a " + cola + "; reintento en 5 s. Causa: " + e.InnerException?.Message);
                            ct.WaitHandle.WaitOne(TimeSpan.FromSeconds(5));
                        }
                        catch (Exception e)
                        {
                            Log.Error("Mensaje inválido (" + e.Message + "). Se mueve a " + Colas.Invalidos + ":\n" + recibido.Cuerpo);
                            Enviar(Colas.Invalidos, recibido.Cuerpo ?? "(cuerpo ilegible)", cola + ": " + e.Message, tx);
                            tx.Commit();
                        }
                    }
                }
            }
        }

        public static CancellationTokenSource CancelarConCtrlC()
        {
            var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (s, e) =>
            {
                e.Cancel = true;
                Log.Info("Deteniendo...");
                cts.Cancel();
            };
            return cts;
        }

        private static string Recortar(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= max ? s : s.Substring(0, max);
        }
    }
}
