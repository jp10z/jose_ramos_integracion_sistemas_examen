using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace AukanGym.Comun
{
    [DataContract(Namespace = "")]
    public class PagoWeb
    {
        [DataMember(Name = "identifier", Order = 1)] public string Identifier { get; set; }
        [DataMember(Name = "amount", Order = 2)] public int Amount { get; set; }
        [DataMember(Name = "paymentType", Order = 3)] public string PaymentType { get; set; }
        [DataMember(Name = "authorizationCode", Order = 4)] public string AuthorizationCode { get; set; }
        [DataMember(Name = "card", Order = 5)] public string Card { get; set; }

        public static List<PagoWeb> ListaDesdeJson(string json)
        {
            var serializer = new DataContractJsonSerializer(typeof(List<PagoWeb>));
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                return (List<PagoWeb>)serializer.ReadObject(stream);
            }
        }

        public static PagoWeb DesdeJson(string json)
        {
            var serializer = new DataContractJsonSerializer(typeof(PagoWeb));
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                return (PagoWeb)serializer.ReadObject(stream);
            }
        }

        public string ToJson()
        {
            var serializer = new DataContractJsonSerializer(typeof(PagoWeb));
            using (var stream = new MemoryStream())
            {
                serializer.WriteObject(stream, this);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }
    }
}
