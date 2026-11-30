package cl.aukangym.integracion.agenda;

import cl.aukangym.integracion.comun.Config;
import cl.aukangym.integracion.comun.EstadoCuenta;
import cl.aukangym.integracion.comun.SuscriptorEstadoCuenta;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.w3c.dom.Document;
import org.w3c.dom.NodeList;

import javax.xml.parsers.DocumentBuilderFactory;
import java.io.ByteArrayInputStream;
import java.net.URI;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.charset.StandardCharsets;
import java.time.Duration;

public class AdapterAgendaApp {
    private static final Logger LOGGER = LoggerFactory.getLogger(AdapterAgendaApp.class);
    private static final String NS = "http://tempuri.org/";
    private static final HttpClient HTTP = HttpClient.newBuilder().connectTimeout(Duration.ofSeconds(5)).build();

    public static void main(String[] args) throws Exception {
        LOGGER.info("Sistema de Agendamiento (SOAP): {}", Config.URL_AGENDA);
        SuscriptorEstadoCuenta.escuchar("agenda", AdapterAgendaApp::actualizarAgenda);
    }

    static void actualizarAgenda(EstadoCuenta estado) throws Exception {
        String operacion = estado.isAlDia() ? "HabilitarUsuario" : "DeshabilitarUsuario";
        String sobre = """
                <s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
                  <s:Body>
                    <%1$s xmlns="%2$s">
                      <clienteId>%3$s</clienteId>
                    </%1$s>
                  </s:Body>
                </s:Envelope>""".formatted(operacion, NS, escaparXml(estado.getClienteId()));

        HttpRequest peticion = HttpRequest.newBuilder(URI.create(Config.URL_AGENDA))
                .timeout(Duration.ofSeconds(10))
                .header("Content-Type", "text/xml; charset=utf-8")
                .header("SOAPAction", "\"" + NS + "IAgendaService/" + operacion + "\"")
                .POST(HttpRequest.BodyPublishers.ofString(sobre, StandardCharsets.UTF_8))
                .build();
        LOGGER.info("Invocando SOAP {}({}):\n{}", operacion, estado.getClienteId(), sobre);

        HttpResponse<String> respuesta = HTTP.send(peticion, HttpResponse.BodyHandlers.ofString());
        if (respuesta.statusCode() != 200) {
            throw new IllegalStateException("SOAP HTTP " + respuesta.statusCode() + ": " + respuesta.body());
        }
        String resultado = leerResultado(respuesta.body(), operacion + "Result");
        LOGGER.info("Cliente {} (saldo {}) -> {} en Agenda. Respuesta SOAP: {}",
                estado.getClienteId(), estado.getSaldo(), estado.isAlDia() ? "HABILITADO" : "SUSPENDIDO", resultado);
    }

    private static String leerResultado(String xml, String elemento) throws Exception {
        DocumentBuilderFactory fabrica = DocumentBuilderFactory.newInstance();
        fabrica.setNamespaceAware(true);
        Document doc = fabrica.newDocumentBuilder()
                .parse(new ByteArrayInputStream(xml.getBytes(StandardCharsets.UTF_8)));
        NodeList nodos = doc.getElementsByTagNameNS(NS, elemento);
        return nodos.getLength() > 0 ? nodos.item(0).getTextContent() : xml;
    }

    private static String escaparXml(String s) {
        return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;");
    }
}
