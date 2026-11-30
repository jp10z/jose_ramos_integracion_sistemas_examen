using System;
using System.Configuration;
using System.ServiceModel;
using AukanGym.Comun;

namespace AukanGym.AdapterContable
{
    internal class Program
    {
        private static void Main()
        {
            var url = ConfigurationManager.AppSettings["UrlContable"] ?? "http://localhost:5001/ContabilidadService";
            var cts = Msmq.CancelarConCtrlC();
            Log.Info("Adapter Contable: " + Colas.Pagos + " -> SOAP " + url + " -> " + Colas.EstadoCuenta);

            using (var contable = new ClienteContable(url))
            {
                Msmq.Escuchar(Colas.Pagos, (mensaje, tx) =>
                {
                    Log.Info("Pago canónico recibido de " + Colas.Pagos + ":\n" + mensaje.Cuerpo);
                    var pago = PagoCanonico.DesdeJson(mensaje.Cuerpo);
                    if (pago.Cliente == null || pago.Pago == null) throw new FormatException("Pago canónico incompleto");

                    EstadoCuentaContable estado;
                    try
                    {
                        Log.Info("Invocando SOAP RegistrarPago(" + pago.Cliente.Rut + ", " + pago.Pago.Monto + ")");
                        estado = contable.RegistrarPago(pago.Cliente.Rut, pago.Pago.Monto);
                    }
                    catch (Exception e) when (e is CommunicationException || e is TimeoutException)
                    {
                        throw new ErrorTransitorioException("Sistema Contable no disponible", e);
                    }

                    var xml = MensajeEstadoCuenta.Crear(estado.ClienteId, estado.Saldo, pago.IdPago);
                    Msmq.Enviar(Colas.EstadoCuenta, xml, "estado " + estado.ClienteId, tx);
                    Log.Ok("Cliente " + estado.ClienteId + " saldo " + estado.Saldo + (estado.Saldo <= 0 ? " (AL DÍA)" : " (CON DEUDA)")
                           + ". Estado de cuenta publicado en " + Colas.EstadoCuenta + ":\n" + xml);
                }, cts.Token);
            }
        }
    }
}
