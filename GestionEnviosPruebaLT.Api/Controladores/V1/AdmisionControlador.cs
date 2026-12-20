using Asp.Versioning;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Extensiones;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}")]
[Authorize(Policy = SeguridadApi.OperarEnvios)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AdmisionControlador : ControllerBase
{
    private readonly IConsultarAdmision _admision;

    public AdmisionControlador(IConsultarAdmision admision)
    {
        _admision = admision;
    }

    [HttpGet("obtenerCiudades")]
    public async Task<RespuestaApi<IReadOnlyList<ElementoCatalogo>>> ObtenerCiudadesAsync(CancellationToken cancelacion)
    {
        return new RespuestaApi<IReadOnlyList<ElementoCatalogo>>(await _admision.ConsultarCiudadesAsync(cancelacion));
    }

    [HttpGet("obtenerTiposDocumento")]
    public async Task<RespuestaApi<IReadOnlyList<ElementoCatalogo>>> ObtenerTiposDocumentoAsync(CancellationToken cancelacion)
    {
        return new RespuestaApi<IReadOnlyList<ElementoCatalogo>>(await _admision.ConsultarTiposDocumentoAsync(cancelacion));
    }

    [HttpGet("obtenerParametrosTarifarios")]
    public async Task<RespuestaApi<ConfiguracionTarifaria>> ObtenerParametrosTarifariosAsync(CancellationToken cancelacion)
    {
        return new RespuestaApi<ConfiguracionTarifaria>(await _admision.ConsultarTarifasAsync(cancelacion));
    }

    [HttpPost("envios/cotizarEnvio")]
    [EndpointSummary("Calcula la tarifa vigente y devuelve la versión que se debe confirmar en la venta.")]
    public async Task<RespuestaApi<Cotizacion>> CotizarEnvioAsync(DatosPaquete paquete, CancellationToken cancelacion)
    {
        return new RespuestaApi<Cotizacion>(await _admision.CotizarEnvioAsync(paquete, cancelacion));
    }
}
