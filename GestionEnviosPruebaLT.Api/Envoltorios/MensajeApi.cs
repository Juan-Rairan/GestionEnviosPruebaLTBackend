namespace GestionEnviosPruebaLT.Api.Envoltorios;

public record MensajeApi(string Codigo, string Texto)
{
    public static readonly MensajeApi OperacionExitosa = new("ENV001", "La operación se realizó correctamente.");
    public static readonly MensajeApi DatosInvalidos = new("ENV002", "Los datos ingresados no son válidos.");
    public static readonly MensajeApi ErrorInterno = new("ENV003", "Ocurrió un error al procesar la solicitud.");
    public static readonly MensajeApi CredencialesInvalidas = new("ENV004", "Las credenciales ingresadas son incorrectas.");
    public static readonly MensajeApi SesionInvalida = new("ENV005", "Se requiere una sesión válida.");
    public static readonly MensajeApi AccesoDenegado = new("ENV006", "No tiene permisos para realizar esta operación.");
    public static readonly MensajeApi RecursoNoEncontrado = new("ENV007", "No se encontró el recurso solicitado.");
    public static readonly MensajeApi ReglaIncumplida = new("ENV008", "La operación incumple una regla de negocio.");
    public static readonly MensajeApi Conflicto = new("ENV009", "La operación entra en conflicto con el estado actual del recurso.");
    public static readonly MensajeApi MetodoNoPermitido = new("ENV010", "El método HTTP no está permitido para este recurso.");
    public static readonly MensajeApi FormatoNoAdmitido = new("ENV011", "El formato del contenido no es compatible.");
    public static readonly MensajeApi ServicioNoDisponible = new("ENV012", "El servicio no está disponible.");
    public static readonly MensajeApi SolicitudRechazada = new("ENV013", "No se pudo atender la solicitud.");
    public static readonly MensajeApi EnvioRegistrado = new("ENV014", "El envío se registró correctamente.");
}
