using Microsoft.AspNetCore.Mvc;

namespace GestionEnviosPruebaLT.Api.Envoltorios;

public class ProblemaApi : ProblemDetails
{
    public bool OperacionExitosa => false;
    public string Codigo { get; }
    public string Mensaje { get; }
    public string[] Errores { get; }
    public object? Resultado => null;
    public int? CodigoEstado => Status;
    public string IdSeguimiento { get; }

    public ProblemaApi(HttpContext contexto, int estado, string? detalle = null,
        string[]? errores = null, MensajeApi? mensaje = null)
    {
        mensaje ??= estado switch
        {
            400 => MensajeApi.DatosInvalidos,
            401 => MensajeApi.SesionInvalida,
            403 => MensajeApi.AccesoDenegado,
            404 => MensajeApi.RecursoNoEncontrado,
            405 => MensajeApi.MetodoNoPermitido,
            409 => MensajeApi.Conflicto,
            415 => MensajeApi.FormatoNoAdmitido,
            422 => MensajeApi.ReglaIncumplida,
            503 => MensajeApi.ServicioNoDisponible,
            >= 500 => MensajeApi.ErrorInterno,
            _ => MensajeApi.SolicitudRechazada
        };

        Codigo = mensaje.Codigo;
        Mensaje = mensaje.Texto;
        Type = $"urn:gestion-envios:{Codigo}";
        Title = Mensaje;
        Status = estado;
        Detail = detalle ?? Mensaje;
        Instance = contexto.Request.Path;
        IdSeguimiento = contexto.TraceIdentifier;
        Errores = errores ?? [Detail];
    }

    public Task EscribirRespuestaAsync(HttpResponse respuesta, CancellationToken cancelacion)
    {
        respuesta.StatusCode = Status ?? StatusCodes.Status500InternalServerError;
        return respuesta.WriteAsJsonAsync(this, options: null,
            contentType: "application/problem+json", cancellationToken: cancelacion);
    }
}
