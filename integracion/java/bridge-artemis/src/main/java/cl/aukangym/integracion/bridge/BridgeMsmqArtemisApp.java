package cl.aukangym.integracion.bridge;

import cl.aukangym.integracion.comun.Config;
import jakarta.jms.Connection;
import jakarta.jms.ConnectionFactory;
import jakarta.jms.DeliveryMode;
import jakarta.jms.Destination;
import jakarta.jms.MessageProducer;
import jakarta.jms.Session;
import jakarta.jms.TextMessage;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import javax.naming.InitialContext;

public class BridgeMsmqArtemisApp {
    private static final Logger LOGGER = LoggerFactory.getLogger(BridgeMsmqArtemisApp.class);

    public static void main(String[] args) {
        if (args.length == 0) {
            LOGGER.error("Uso: bridge-artemis.bat \"<cuerpo del mensaje MSMQ>\"");
            System.exit(2);
        }

        String mensaje = quitarComillas(String.join(" ", args).trim());
        try {
            reenviar(mensaje);
        } catch (Exception e) {
            LOGGER.error("No fue posible reenviar el mensaje a Artemis: {}\n{}", e, mensaje);
            System.exit(1);
        }
    }

    static void reenviar(String mensaje) throws Exception {
        InitialContext jndi = new InitialContext();
        try {
            ConnectionFactory fabrica = (ConnectionFactory) jndi.lookup("ConnectionFactory");
            Destination destino = (Destination) jndi.lookup("topicos/EstadoCuenta");

            try (Connection conexion = fabrica.createConnection(Config.BROKER_USUARIO, Config.BROKER_PASSWORD)) {
                Session sesion = conexion.createSession(false, Session.AUTO_ACKNOWLEDGE);
                MessageProducer productor = sesion.createProducer(destino);
                productor.setDeliveryMode(DeliveryMode.PERSISTENT);

                TextMessage texto = sesion.createTextMessage(mensaje);
                texto.setStringProperty("origen", "MSMQ");
                productor.send(texto);

                LOGGER.info("Mensaje MSMQ reenviado a {} (JMSMessageID {}):\n{}", destino, texto.getJMSMessageID(), mensaje);
            }
        } finally {
            jndi.close();
        }
    }

    private static String quitarComillas(String s) {
        if (s.length() >= 2 && s.startsWith("\"") && s.endsWith("\"")) {
            return s.substring(1, s.length() - 1);
        }
        return s;
    }
}
