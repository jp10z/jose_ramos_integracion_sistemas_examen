using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace AukanGym.Comun
{
    [DataContract(Namespace = "")]
    public class PagoCanonico
    {
        public const string Version = "1.0";

        [DataMember(Name = "versionEsquema", Order = 1)] public string VersionEsquema { get; set; }
        [DataMember(Name = "idPago", Order = 2)] public string IdPago { get; set; }
        [DataMember(Name = "idOrigen", Order = 3)] public string IdOrigen { get; set; }
        [DataMember(Name = "origen", Order = 4)] public OrigenPago Origen { get; set; }
        [DataMember(Name = "cliente", Order = 5)] public ClientePago Cliente { get; set; }
        [DataMember(Name = "pago", Order = 6)] public DetallePago Pago { get; set; }
        [DataMember(Name = "fechaProcesamiento", Order = 7)] public string FechaProcesamiento { get; set; }

        public static PagoCanonico Nuevo(string idOrigen)
        {
            return new PagoCanonico
            {
                VersionEsquema = Version,
                IdPago = Guid.NewGuid().ToString(),
                IdOrigen = idOrigen,
                FechaProcesamiento = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss")
            };
        }

        public string ToJson()
        {
            var serializer = new DataContractJsonSerializer(typeof(PagoCanonico));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, this);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        public static PagoCanonico DesdeJson(string json)
        {
            var serializer = new DataContractJsonSerializer(typeof(PagoCanonico));
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                return (PagoCanonico)serializer.ReadObject(stream);
            }
        }
    }

    [DataContract(Namespace = "")]
    public class OrigenPago
    {
        public const string CanalSucursal = "SUCURSAL";
        public const string CanalWeb = "WEB";

        [DataMember(Name = "canal", Order = 1)] public string Canal { get; set; }

        [DataMember(Name = "sucursal", Order = 2, EmitDefaultValue = false)] public string Sucursal { get; set; }
    }

    [DataContract(Namespace = "")]
    public class ClientePago
    {
        [DataMember(Name = "rut", Order = 1)] public string Rut { get; set; }
    }

    [DataContract(Namespace = "")]
    public class DetallePago
    {
        public const string TarjetaCredito = "TARJETA_CREDITO";
        public const string TarjetaDebito = "TARJETA_DEBITO";
        public const string Efectivo = "EFECTIVO";
        public const string Otro = "OTRO";

        [DataMember(Name = "fecha", Order = 1)] public string Fecha { get; set; }

        [DataMember(Name = "monto", Order = 2)] public int Monto { get; set; }
        [DataMember(Name = "moneda", Order = 3)] public string Moneda { get; set; }

        [DataMember(Name = "formaPago", Order = 4)] public string FormaPago { get; set; }
        [DataMember(Name = "codigoAutorizacion", Order = 5, EmitDefaultValue = false)] public string CodigoAutorizacion { get; set; }

        [DataMember(Name = "tarjeta", Order = 6, EmitDefaultValue = false)] public string Tarjeta { get; set; }
    }

    public static class Rut
    {
        public static string Normalizar(string rut)
        {
            if (string.IsNullOrWhiteSpace(rut)) throw new ArgumentException("RUT vacío");
            var limpio = rut.Replace(".", "").Replace(" ", "").Trim().ToLowerInvariant();
            if (!limpio.Contains("-") && limpio.Length > 1)
            {
                limpio = limpio.Substring(0, limpio.Length - 1) + "-" + limpio.Substring(limpio.Length - 1);
            }
            return limpio;
        }
    }
}
