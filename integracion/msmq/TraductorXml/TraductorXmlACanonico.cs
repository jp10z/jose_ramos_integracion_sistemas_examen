using System;
using System.Xml.Linq;
using AukanGym.Comun;

namespace AukanGym.TraductorXml
{
    public static class TraductorXmlACanonico
    {
        public static PagoCanonico Traducir(string pagoXml)
        {
            var pago = XElement.Parse(pagoXml);
            var sucursal = Atributo(pago, "sucursal");
            var archivo = Atributo(pago, "archivo");
            var numero = Atributo(pago, "numero");

            var canonico = PagoCanonico.Nuevo(archivo + "#" + numero);
            canonico.Origen = new OrigenPago { Canal = OrigenPago.CanalSucursal, Sucursal = sucursal };
            canonico.Cliente = new ClientePago { Rut = Rut.Normalizar(Elemento(pago, "Rut", true)) };
            canonico.Pago = new DetallePago
            {
                Fecha = DateTime.Parse(Atributo(pago, "fecha")).ToString("yyyy-MM-dd"),
                Monto = int.Parse(Elemento(pago, "Monto", true)),
                Moneda = "CLP",
                FormaPago = FormaPago(Elemento(pago, "FormaPago", true)),
                CodigoAutorizacion = Elemento(pago, "CodigoAutorizacion", false),
                Tarjeta = Elemento(pago, "Tarjeta", false)
            };
            return canonico;
        }

        private static string FormaPago(string codigo)
        {
            switch (codigo.Trim().ToUpperInvariant())
            {
                case "TC": return DetallePago.TarjetaCredito;
                case "TD": return DetallePago.TarjetaDebito;
                case "EF": return DetallePago.Efectivo;
                default: return DetallePago.Otro;
            }
        }

        private static string Atributo(XElement e, string nombre)
        {
            var a = e.Attribute(nombre);
            if (a == null) throw new FormatException("Falta el atributo " + nombre);
            return a.Value;
        }

        private static string Elemento(XElement e, string nombre, bool obligatorio)
        {
            var hijo = e.Element(nombre);
            var valor = hijo == null ? null : hijo.Value.Trim();
            if (string.IsNullOrEmpty(valor))
            {
                if (obligatorio) throw new FormatException("Falta el elemento <" + nombre + ">");
                return null;
            }
            return valor;
        }
    }
}
