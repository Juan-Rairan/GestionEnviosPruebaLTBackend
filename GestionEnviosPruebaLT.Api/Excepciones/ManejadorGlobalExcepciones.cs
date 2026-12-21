using FluentValidation;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Dominio.Excepciones;
using Microsoft.AspNetCore.Diagnostics;

namespace GestionEnviosPruebaLT.Api.Excepciones;

public class ManejadorGlobalExcepciones : IExceptionHandler
{
    private readonly ILogger<ManejadorGlobalExcepciones> _registro;

    public ManejadorGlobalExcepciones(ILogger<ManejadorGlobalExcepciones> registro)
    {
        _registro = registro;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception excepcion,
        CancellationToken cancelacion)
    {
        if (contexto.RequestAborted.IsCancellationRequested)
        {
            contexto.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;
            _registro.LogInformation("El cliente canceló la solicitud {IdSeguimiento}", contexto.TraceIdentifier);
            return true;
        }

        ProblemaApi problema = excepcion switch
        {
            ValidationException validacion => new ProblemaApi(contexto, 400,
                errores: validacion.Errors.Select(error => error.ErrorMessage).Distinct().ToArray()),
            BadHttpRequestException solicitud => new ProblemaApi(contexto, solicitud.StatusCode),
            CredencialesInvalidasExcepcion => new ProblemaApi(contexto, 401, mensaje: MensajeApi.CredencialesInvalidas),
            SesionInvalidaExcepcion => new ProblemaApi(contexto, 401),
            RecursoNoEncontradoExcepcion => new ProblemaApi(contexto, 404, excepcion.Message),
            ConflictoExcepcion => new ProblemaApi(contexto, 409, excepcion.Message),
            ReglaNegocioExcepcion => new ProblemaApi(contexto, 422, excepcion.Message),
            _ => new ProblemaApi(contexto, 500)
        };

        if (problema.Status >= 500)
        {
            _registro.LogError(excepcion, "Error al procesar la solicitud {IdSeguimiento}", problema.IdSeguimiento);
        }
        else
        {
            _registro.LogInformation("Solicitud {IdSeguimiento} rechazada con {Codigo}", problema.IdSeguimiento, problema.Codigo);
        }

        await problema.EscribirRespuestaAsync(contexto.Response, cancelacion);
        return true;
    }
}
