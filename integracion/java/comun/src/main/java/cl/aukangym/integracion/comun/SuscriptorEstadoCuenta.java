package cl.aukangym.integracion.comun;

import jakarta.jms.Connection;
import jakarta.jms.ConnectionFactory;
import jakarta.jms.JMSException;
import jakarta.jms.Message;
import jakarta.jms.MessageConsumer;
import jakarta.jms.Session;
import jakarta.jms.TextMessage;
import jakarta.jms.Topic;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import javax.naming.InitialContext;
import java.util.concurrent.CountDownLatch;

public final class SuscriptorEstadoCuenta {
    @FunctionalInterface
    public interface Procesador {
        void procesar(EstadoCuenta estado) throws Exception;
    }

    private static final Logger LOGGER = LoggerFactory.getLogger(SuscriptorEstadoCuenta.class);

    private SuscriptorEstadoCuenta() { }

    public static void escuchar(String nombreAdapter, Procesador procesador) throws Exception {
        String clientId     = Config.PREFIJO + "-" + nombreAdapter;
        String suscripcion  = Config.PREFIJO + "-" + nombreAdapter;

        InitialContext jndi = new InitialContext();
        ConnectionFactory fabrica = (ConnectionFactory) jndi.lookup("ConnectionFactory");
        Topic topico = (Topic) jndi.lookup("topicos/EstadoCuenta");

        CountDownLatch fin = new CountDownLatch(1);
        try (Connection conexion = fabrica.createConnection(Config.BROKER_USUARIO, Config.BROKER_PASSWORD)) {
            conexion.setClientID(clientId);
            Session sesion = conexion.createSession(true, Session.SESSION_TRANSACTED);
            MessageConsumer consumidor = sesion.createDurableConsumer(topico, suscripcion);

            consumidor.setMessageListener(mensaje -> manejar(sesion, mensaje, procesador));
            conexion.start();

            LOGGER.info("Adapter {} suscrito a {} (suscripción durable '{}', cola en Artemis '{}.{}'). Ctrl+C para salir.",
                    nombreAdapter, topico, suscripcion, clientId, suscripcion);

            Runtime.getRuntime().addShutdownHook(new Thread(fin::countDown));
            fin.await();
            LOGGER.info("Deteniendo adapter {}...", nombreAdapter);
        } finally {
            jndi.close();
        }
    }

    private static void manejar(Session sesion, Message mensaje, Procesador procesador) {
        try {
            String xml = ((TextMessage) mensaje).getText();
            LOGGER.info("Mensaje recibido (intento {}):\n{}", mensaje.getIntProperty("JMSXDeliveryCount"), xml);
            EstadoCuenta estado = EstadoCuenta.desdeXml(xml);
            procesador.procesar(estado);
            sesion.commit();
        } catch (Exception e) {
            LOGGER.error("No fue posible procesar el mensaje; se hace rollback para reintentar: {}", e.toString());
            try {
                sesion.rollback();
            } catch (JMSException re) {
                LOGGER.error("Error en rollback", re);
            }
        }
    }
}
