using Asp.Versioning;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestionEnviosPruebaLT.Api.Controladores.V1;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/autenticacion")]
[AllowAnonymous]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AutenticacionControlador : ControllerBase
{
    private const string CookieRenovacion = "renovacionEnvios";
    private readonly IGestionarSesiones _sesiones;

    public AutenticacionControlador(IGestionarSesiones sesiones)
    {
        _sesiones = sesiones;
    }

    [HttpPost("iniciarSesion")]
    public async Task<RespuestaApi<Acceso>> IniciarSesionAsync(IniciarSesionComando solicitud, CancellationToken cancelacion)
    {
        Sesion sesion = await _sesiones.IniciarSesionAsync(solicitud, cancelacion);
        return EntregarAcceso(sesion);
    }

    [HttpPost("renovarSesion")]
    public async Task<ActionResult<RespuestaApi<Acceso>>> RenovarSesionAsync(CancellationToken cancelacion)
    {
        string? token = Request.Cookies[CookieRenovacion];
        if (string.IsNullOrWhiteSpace(token))
        {
            return Unauthorized(new ProblemaApi(HttpContext, StatusCodes.Status401Unauthorized));
        }

        Sesion? sesion = await _sesiones.RenovarSesionAsync(token, cancelacion);
        if (sesion is null)
        {
            return Unauthorized(new ProblemaApi(HttpContext, StatusCodes.Status401Unauthorized));
        }

        return EntregarAcceso(sesion);
    }

    [HttpPost("cerrarSesion")]
    public async Task<RespuestaApi<bool>> CerrarSesionAsync(CancellationToken cancelacion)
    {
        string? token = Request.Cookies[CookieRenovacion];
        if (token is not null)
        {
            await _sesiones.CerrarSesionAsync(token, cancelacion);
        }

        Response.Cookies.Delete(CookieRenovacion, CrearOpcionesCookie());
        return new RespuestaApi<bool>(true);
    }

    private RespuestaApi<Acceso> EntregarAcceso(Sesion sesion)
    {
        CookieOptions opciones = CrearOpcionesCookie();
        opciones.Expires = sesion.ExpiracionRenovacion;
        Response.Cookies.Append(CookieRenovacion, sesion.TokenRenovacion, opciones);
        return new RespuestaApi<Acceso>(sesion.Acceso);
    }

    private static CookieOptions CrearOpcionesCookie() => new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/api/v1/autenticacion"
    };
}
