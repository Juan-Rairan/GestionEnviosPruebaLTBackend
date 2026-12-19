using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/estado")]
public class EstadoControlador : ControllerBase
{
    private readonly HealthCheckService _verificadorEstado;

    public EstadoControlador(HealthCheckService verificadorEstado)
    {
        _verificadorEstado = verificadorEstado;
    }

    [HttpGet]
    [EndpointSummary("Consulta la disponibilidad de la API.")]
    [ProducesResponseType<RespuestaEstado>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaEstado>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<RespuestaEstado>> ConsultarEstadoAsync(CancellationToken cancelacion)
    {
        HealthReport informe = await _verificadorEstado.CheckHealthAsync(cancelacion);

        if (informe.Status == HealthStatus.Unhealthy)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new RespuestaEstado("No disponible"));
        }

        return Ok(new RespuestaEstado("Disponible"));
    }
}

public record RespuestaEstado(string Estado);
