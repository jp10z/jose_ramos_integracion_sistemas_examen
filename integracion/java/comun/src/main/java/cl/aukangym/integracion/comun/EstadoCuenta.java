package cl.aukangym.integracion.comun;

import jakarta.xml.bind.JAXBContext;
import jakarta.xml.bind.JAXBException;
import jakarta.xml.bind.annotation.XmlAccessType;
import jakarta.xml.bind.annotation.XmlAccessorType;
import jakarta.xml.bind.annotation.XmlElement;
import jakarta.xml.bind.annotation.XmlRootElement;

import java.io.StringReader;

@XmlRootElement(name = "EstadoCuenta")
@XmlAccessorType(XmlAccessType.FIELD)
public class EstadoCuenta {
    @XmlElement(name = "ClienteId")          private String clienteId;
    @XmlElement(name = "Saldo")              private int saldo;
    @XmlElement(name = "AlDia")              private Boolean alDia;
    @XmlElement(name = "IdPago")             private String idPago;
    @XmlElement(name = "FechaActualizacion") private String fechaActualizacion;

    private static final JAXBContext CONTEXTO;
    static {
        try {
            CONTEXTO = JAXBContext.newInstance(EstadoCuenta.class);
        } catch (JAXBException e) {
            throw new ExceptionInInitializerError(e);
        }
    }

    public static EstadoCuenta desdeXml(String xml) throws JAXBException {
        return (EstadoCuenta) CONTEXTO.createUnmarshaller().unmarshal(new StringReader(xml));
    }

    public String getClienteId() { return clienteId; }
    public int getSaldo() { return saldo; }
    public String getIdPago() { return idPago; }

    public boolean isAlDia() { return alDia != null ? alDia : saldo <= 0; }

    @Override
    public String toString() {
        return "EstadoCuenta[clienteId=" + clienteId + ", saldo=" + saldo + ", alDia=" + isAlDia() + "]";
    }
}
