package cl.aukangym.integracion.controlacceso;

import cl.aukangym.integracion.comun.Config;
import cl.aukangym.integracion.comun.EstadoCuenta;
import cl.aukangym.integracion.comun.SuscriptorEstadoCuenta;
import com.google.gson.Gson;
import com.google.gson.JsonObject;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import java.net.URI;
import java.net.URLEncoder;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.charset.StandardCharsets;
import java.time.Duration;

public class AdapterControlAccesoApp {
    private static final Logger LOGGER = LoggerFactory.getLogger(AdapterControlAccesoApp.class);
    private static final HttpClient HTTP = HttpClient.newBuilder().connectTimeout(Duration.ofSeconds(5)).build();
    private static final Gson GSON = new Gson();

    public static void main(String[] args) throws Exception {
        LOGGER.info("Sistema de Control de Acceso: {}", Config.URL_CONTROL_ACCESO);
        SuscriptorEstadoCuenta.escuchar("control-acceso", AdapterControlAccesoApp::actualizarUsuario);
    }

    static void actualizarUsuario(EstadoCuenta estado) throws Exception {
        String rut = estado.getClienteId();
        boolean habilitar = estado.isAlDia();

        String url = Config.URL_CONTROL_ACCESO + "/" + URLEncoder.encode(rut, StandardCharsets.UTF_8)
                + "?habilitado=" + habilitar;
        HttpRequest patch = HttpRequest.newBuilder(URI.create(url))
                .timeout(Duration.ofSeconds(10))
                .method("PATCH", HttpRequest.BodyPublishers.noBody())
                .build();
        HttpResponse<String> respuesta = HTTP.send(patch, HttpResponse.BodyHandlers.ofString());

        if (respuesta.statusCode() == 404) {
            LOGGER.warn("Usuario {} no existe en Control de Acceso; se crea.", rut);
            respuesta = crearUsuario(rut, habilitar);
        }
        if (respuesta.statusCode() / 100 != 2) {
            throw new IllegalStateException("HTTP " + respuesta.statusCode() + ": " + respuesta.body());
        }
        LOGGER.info("Cliente {} (saldo {}) -> {} en Control de Acceso. Respuesta HTTP {}: {}",
                rut, estado.getSaldo(), habilitar ? "HABILITADO" : "DESHABILITADO",
                respuesta.statusCode(), respuesta.body());
    }

    private static HttpResponse<String> crearUsuario(String rut, boolean habilitar) throws Exception {
        JsonObject usuario = new JsonObject();
        usuario.addProperty("rut", rut);
        usuario.addProperty("nombre", "");
        usuario.addProperty("email", "");
        usuario.addProperty("telefono", "");
        usuario.addProperty("habilitado", habilitar);

        HttpRequest post = HttpRequest.newBuilder(URI.create(Config.URL_CONTROL_ACCESO))
                .timeout(Duration.ofSeconds(10))
                .header("Content-Type", "application/json; charset=utf-8")
                .POST(HttpRequest.BodyPublishers.ofString(GSON.toJson(usuario)))
                .build();
        return HTTP.send(post, HttpResponse.BodyHandlers.ofString());
    }
}
