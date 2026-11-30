using AukanGym.Comun;

namespace AukanGym.TraductorXml
{
    internal class Program
    {
        private static void Main()
        {
            var cts = Msmq.CancelarConCtrlC();
            Log.Info("Traductor XML -> JSON canónico: " + Colas.SucPagos + " -> " + Colas.Pagos);

            Msmq.Escuchar(Colas.SucPagos, (mensaje, tx) =>
            {
                Log.Info("Mensaje recibido de " + Colas.SucPagos + ":\n" + mensaje.Cuerpo);
                var canonico = TraductorXmlACanonico.Traducir(mensaje.Cuerpo);
                var json = canonico.ToJson();
                Msmq.Enviar(Colas.Pagos, json, "pago " + canonico.IdPago, tx);
                Log.Ok("Pago " + canonico.IdPago + " publicado en " + Colas.Pagos + ":\n" + json);
            }, cts.Token);
        }
    }
}
