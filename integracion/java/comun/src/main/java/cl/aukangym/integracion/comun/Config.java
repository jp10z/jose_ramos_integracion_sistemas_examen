package cl.aukangym.integracion.comun;

public final class Config {
    public static final String PREFIJO = "jra";

    public static final String BROKER_USUARIO  = env("AUKAN_BROKER_USER", "aukan");
    public static final String BROKER_PASSWORD = env("AUKAN_BROKER_PASSWORD", "aukan");

    public static final String URL_CONTROL_ACCESO = env("AUKAN_URL_CONTROL_ACCESO", "http://localhost:5003/api/users");
    public static final String URL_AGENDA         = env("AUKAN_URL_AGENDA", "http://localhost:5002/AgendaService");

    private Config() { }

    public static String env(String nombre, String porDefecto) {
        String valor = System.getenv(nombre);
        return (valor == null || valor.isBlank()) ? porDefecto : valor;
    }
}
