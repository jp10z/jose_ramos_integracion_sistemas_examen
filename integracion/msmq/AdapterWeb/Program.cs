using System;
using System.Configuration;
using System.Messaging;
using System.Net.Http;
using AukanGym.Comun;

namespace AukanGym.AdapterWeb
{
    internal class Program
    {
        private static int Main(string[] args)
        {
            var url = args.Length > 0 ? args[0] : (ConfigurationManager.AppSettings["UrlPagosHoy"] ?? "http://localhost:5000/api/payments/today");
            Log.Info("Adapter Web: GET " + url + " -> cola " + Msmq.Ruta(Colas.WebPagos));

            string json;
            try
            {
                using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
                {
                    json = http.GetStringAsync(url).GetAwaiter().GetResult();
                }
            }
            catch (Exception e)
            {
                Log.Error("No fue posible consultar " + url + ": " + (e.InnerException ?? e).Message);
                return 1;
            }
            Log.Info("Respuesta de la API:\n" + json);

            var pagos = PagoWeb.ListaDesdeJson(json);
            using (var tx = new MessageQueueTransaction())
            {
                tx.Begin();
                try
                {
                    foreach (var pago in pagos)
                    {
                        var mensaje = pago.ToJson();
                        Msmq.Enviar(Colas.WebPagos, mensaje, "pago web " + pago.AuthorizationCode, tx);
                        Log.Info("Pago enviado a " + Colas.WebPagos + ": " + mensaje);
                    }
                    tx.Commit();
                }
                catch (Exception e)
                {
                    tx.Abort();
                    Log.Error("Error al enviar a MSMQ, no se envió ningún pago: " + e.Message);
                    return 1;
                }
            }
            Log.Ok("Fin: " + pagos.Count + " pago(s) web enviados a " + Colas.WebPagos);
            return 0;
        }
    }
}
