using System;
using AukanGym.Comun;

namespace AukanGym.TraductorWeb
{
    public static class TraductorWebACanonico
    {
        public static PagoCanonico Traducir(string pagoJson, DateTime fechaEnvio)
        {
            var web = PagoWeb.DesdeJson(pagoJson);
            if (string.IsNullOrWhiteSpace(web.Identifier)) throw new FormatException("Falta identifier");
            if (web.Amount <= 0) throw new FormatException("amount inválido: " + web.Amount);

            var canonico = PagoCanonico.Nuevo("web:" + web.AuthorizationCode);
            canonico.Origen = new OrigenPago { Canal = OrigenPago.CanalWeb };
            canonico.Cliente = new ClientePago { Rut = Rut.Normalizar(web.Identifier) };
            canonico.Pago = new DetallePago
            {
                Fecha = fechaEnvio.ToString("yyyy-MM-dd"),
                Monto = web.Amount,
                Moneda = "CLP",
                FormaPago = FormaPago(web.PaymentType),
                CodigoAutorizacion = string.IsNullOrWhiteSpace(web.AuthorizationCode) ? null : web.AuthorizationCode,
                Tarjeta = string.IsNullOrWhiteSpace(web.Card) ? null : web.Card
            };
            return canonico;
        }

        private static string FormaPago(string tipo)
        {
            switch ((tipo ?? "").Trim().ToLowerInvariant())
            {
                case "credit card": return DetallePago.TarjetaCredito;
                case "debit card": return DetallePago.TarjetaDebito;
                case "cash": return DetallePago.Efectivo;
                default: return DetallePago.Otro;
            }
        }
    }
}
