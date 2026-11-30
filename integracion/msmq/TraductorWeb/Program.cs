using AukanGym.Comun;

namespace AukanGym.TraductorWeb
{
    internal class Program
    {
        private static void Main()
        {
            var cts = Msmq.CancelarConCtrlC();
            Log.Info("Traductor JSON Web -> JSON canónico: " + Colas.WebPagos + " -> " + Colas.Pagos);

            Msmq.Escuchar(Colas.WebPagos, (mensaje, tx) =>
            {
                Log.Info("Mensaje recibido de " + Colas.WebPagos + ":\n" + mensaje.Cuerpo);
                var canonico = TraductorWebACanonico.Traducir(mensaje.Cuerpo, mensaje.FechaEnvio);
                var json = canonico.ToJson();
                Msmq.Enviar(Colas.Pagos, json, "pago " + canonico.IdPago, tx);
                Log.Ok("Pago " + canonico.IdPago + " publicado en " + Colas.Pagos + ":\n" + json);
            }, cts.Token);
        }
    }
}
