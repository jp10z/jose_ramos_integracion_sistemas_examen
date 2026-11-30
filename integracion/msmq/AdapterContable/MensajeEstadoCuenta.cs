using System;
using System.Xml.Linq;

namespace AukanGym.AdapterContable
{
    public static class MensajeEstadoCuenta
    {
        public static string Crear(string clienteId, int saldo, string idPago)
        {
            var xml = new XElement("EstadoCuenta",
                new XElement("ClienteId", clienteId),
                new XElement("Saldo", saldo),
                new XElement("AlDia", saldo <= 0 ? "true" : "false"),
                new XElement("IdPago", idPago),
                new XElement("FechaActualizacion", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")));
            return xml.ToString(SaveOptions.DisableFormatting);
        }
    }
}
