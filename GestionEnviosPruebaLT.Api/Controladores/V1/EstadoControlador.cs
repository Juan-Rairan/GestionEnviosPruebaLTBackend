using Asp.Versioning;
using GestionEnviosPruebaLT.Api.Envoltorios;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}")]
public class EstadoControlador : ControllerBase
{
    private readonly HealthCheckService _verificadorEstado;

    public EstadoControlador(HealthCheckService verificadorEstado)
    {
        _verificadorEstado = verificadorEstado;
    }

    [HttpGet("obtenerEstado")]
    [EndpointSummary("Consulta la disponibilidad de la API.")]
    [ProducesResponseType<RespuestaApi<RespuestaEstado>>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<ProblemaApi>(StatusCodes.Status503ServiceUnavailable, "application/problem+json")]
    public async Task<ActionResult<RespuestaApi<RespuestaEstado>>> ObtenerEstadoAsync(CancellationToken cancelacion)
    {
        HealthReport informe = await _verificadorEstado.CheckHealthAsync(cancelacion);

        if (informe.Status == HealthStatus.Unhealthy)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new ProblemaApi(HttpContext, 503));
        }

        RespuestaEstado estado = new RespuestaEstado("Disponible");
        return Ok(new RespuestaApi<RespuestaEstado>(estado));
    }
}

public record RespuestaEstado(string Estado);
