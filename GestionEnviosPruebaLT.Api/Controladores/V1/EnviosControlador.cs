using Asp.Versioning;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Extensiones;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/envios")]
[Authorize(Policy = SeguridadApi.OperarEnvios)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class EnviosControlador : ControllerBase
{
    private readonly IRegistrarEnvio _registro;
    private readonly IConsultarEnvios _consultas;

    public EnviosControlador(IRegistrarEnvio registro, IConsultarEnvios consultas)
    {
        _registro = registro;
        _consultas = consultas;
    }

    [HttpPost("registrarEnvio")]
    [EndpointSummary("Confirma la venta con la versión de la cotización y genera la remesa y la factura.")]
    [ProducesResponseType<RespuestaApi<VentaRegistrada>>(StatusCodes.Status201Created)]
    public async Task<ActionResult<RespuestaApi<VentaRegistrada>>> RegistrarEnvioAsync(
        RegistrarEnvioComando solicitud, CancellationToken cancelacion)
    {
        if (!long.TryParse(User.FindFirst("sub")?.Value, out long idUsuario))
        {
            return Unauthorized();
        }

        VentaRegistrada venta = await _registro.RegistrarEnvioAsync(solicitud, idUsuario, cancelacion);
        return CreatedAtRoute(nameof(ObtenerEnvioAsync),
            new { version = RouteData.Values["version"], numeroRemesa = venta.NumeroRemesa },
            new RespuestaApi<VentaRegistrada>(venta, MensajeApi.EnvioRegistrado, StatusCodes.Status201Created));
    }

    [HttpGet("obtenerEnvio/{numeroRemesa:long}", Name = nameof(ObtenerEnvioAsync))]
    public async Task<RespuestaApi<EnvioRegistrado>> ObtenerEnvioAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        return new RespuestaApi<EnvioRegistrado>(await _consultas.ConsultarEnvioAsync(numeroRemesa, cancelacion));
    }

    [HttpGet("obtenerRemesa/{numeroRemesa:long}")]
    public async Task<RespuestaApi<Remesa>> ObtenerRemesaAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        return new RespuestaApi<Remesa>(await _consultas.ConsultarRemesaAsync(numeroRemesa, cancelacion));
    }

    [HttpGet("obtenerFactura/{numeroRemesa:long}")]
    public async Task<RespuestaApi<Factura>> ObtenerFacturaAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        return new RespuestaApi<Factura>(await _consultas.ConsultarFacturaAsync(numeroRemesa, cancelacion));
    }
}
