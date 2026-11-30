using System;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace AukanGym.AdapterContable
{
    [ServiceContract(Namespace = "http://tempuri.org/", Name = "IContabilidadService")]
    public interface IContabilidadService
    {
        [OperationContract]
        EstadoCuentaContable RegistrarPago(string clienteId, int monto);
    }

    [DataContract(Name = "EstadoCuenta", Namespace = "http://schemas.datacontract.org/2004/07/SistemaContable")]
    public class EstadoCuentaContable
    {
        [DataMember] public string ClienteId { get; set; }
        [DataMember] public int Saldo { get; set; }
    }

    public class ClienteContable : IDisposable
    {
        private readonly ChannelFactory<IContabilidadService> fabrica;

        public ClienteContable(string url)
        {
            var binding = new BasicHttpBinding { SendTimeout = TimeSpan.FromSeconds(15) };
            fabrica = new ChannelFactory<IContabilidadService>(binding, new EndpointAddress(url));
        }

        public EstadoCuentaContable RegistrarPago(string clienteId, int monto)
        {
            var canal = fabrica.CreateChannel();
            var comunicacion = (ICommunicationObject)canal;
            try
            {
                var resultado = canal.RegistrarPago(clienteId, monto);
                comunicacion.Close();
                return resultado;
            }
            catch
            {
                comunicacion.Abort();
                throw;
            }
        }

        public void Dispose()
        {
            try { fabrica.Close(); } catch { fabrica.Abort(); }
        }
    }
}
