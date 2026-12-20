using Asp.Versioning;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Extensiones;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/reportes")]
[Authorize(Policy = SeguridadApi.ConsultarReportes)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ReportesControlador : ControllerBase
{
    private readonly IConsultarEnvios _consultas;

    public ReportesControlador(IConsultarEnvios consultas)
    {
        _consultas = consultas;
    }

    [HttpGet("obtenerReporteVentas")]
    [EndpointSummary("Ventas por remesa, días de Colombia y códigos DANE de origen y destino. Solo coordinadores.")]
    public async Task<RespuestaApi<ReporteVentas>> ObtenerReporteVentasAsync(
        [FromQuery] ConsultarVentasConsulta consulta, CancellationToken cancelacion)
    {
        return new RespuestaApi<ReporteVentas>(await _consultas.ConsultarVentasAsync(consulta, cancelacion));
    }
}
