using Asp.Versioning;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Seguridad;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/portal")]
[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class PortalControlador(IGestionarSesiones gestor, SesionesPortal sesiones) : ControllerBase
{
    public record Perfil(string Usuario, string[] Roles, DateTime Expiracion, DateTime ExpiracionSesion);

    [HttpPost("iniciarSesion")]
    public async Task<RespuestaApi<Perfil>> IniciarSesionAsync(IniciarSesionComando solicitud, CancellationToken cancelacion)
    {
        Sesion sesion = await gestor.IniciarSesionAsync(solicitud, cancelacion);
        await CerrarAnteriorAsync(cancelacion);
        sesiones.Crear(HttpContext, sesion);
        return Responder(sesion.Acceso);
    }

    [HttpPost("renovarSesion")]
    public async Task<RespuestaApi<Perfil>> RenovarSesionAsync(CancellationToken cancelacion)
    {
        SesionesPortal.Entrada entrada = sesiones.Buscar(HttpContext) ?? throw new SesionInvalidaExcepcion();
        await entrada.Exclusividad.WaitAsync(cancelacion);
        try
        {
            if (sesiones.Buscar(HttpContext) != entrada) throw new SesionInvalidaExcepcion();
            Sesion? nueva = await gestor.RenovarSesionAsync(entrada.Actual.TokenRenovacion, cancelacion);
            if (nueva is null)
            {
                sesiones.Eliminar(HttpContext);
                throw new SesionInvalidaExcepcion();
            }
            entrada.Actual = nueva;
            return Responder(nueva.Acceso);
        }
        finally { entrada.Exclusividad.Release(); }
    }

    [HttpPost("cerrarSesion")]
    public async Task<RespuestaApi<bool>> CerrarSesionAsync(CancellationToken cancelacion)
    {
        await CerrarAnteriorAsync(cancelacion);
        return new RespuestaApi<bool>(true);
    }

    private async Task CerrarAnteriorAsync(CancellationToken cancelacion)
    {
        SesionesPortal.Entrada? entrada = sesiones.Buscar(HttpContext);
        if (entrada is null)
        {
            if (Request.Cookies.ContainsKey(SesionesPortal.Cookie)) sesiones.Eliminar(HttpContext);
            return;
        }
        await entrada.Exclusividad.WaitAsync(cancelacion);
        try
        {
            await gestor.CerrarSesionAsync(entrada.Actual.TokenRenovacion, cancelacion);
            sesiones.Eliminar(HttpContext);
        }
        finally { entrada.Exclusividad.Release(); }
    }

    private static RespuestaApi<Perfil> Responder(Acceso acceso) => new RespuestaApi<Perfil>(
        new Perfil(acceso.Usuario, acceso.Roles, acceso.Expiracion, acceso.ExpiracionSesion));
}
