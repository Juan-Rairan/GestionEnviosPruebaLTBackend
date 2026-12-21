using System.Security.Cryptography;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using Microsoft.Extensions.Caching.Memory;

namespace GestionEnviosPruebaLT.Api.Seguridad;

public class SesionesPortal(IMemoryCache memoria)
{
    public const string Cookie = "sesionEnvios";

    public class Entrada(Sesion sesion)
    {
        public Sesion Actual { get; set; } = sesion;
        public SemaphoreSlim Exclusividad { get; } = new SemaphoreSlim(1, 1);
    }

    private static CookieOptions Opciones() => new CookieOptions
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/api/v1"
    };

    public void Crear(HttpContext contexto, Sesion sesion)
    {
        string identificador = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        memoria.Set(identificador, new Entrada(sesion), new DateTimeOffset(sesion.ExpiracionRenovacion));
        CookieOptions opciones = Opciones();
        opciones.Expires = sesion.ExpiracionRenovacion;
        contexto.Response.Cookies.Append(Cookie, identificador, opciones);
    }

    public Entrada? Buscar(HttpContext contexto)
    {
        string? identificador = contexto.Request.Cookies[Cookie];
        return identificador is { Length: 64 } ? memoria.Get<Entrada>(identificador) : null;
    }

    public void Eliminar(HttpContext contexto)
    {
        if (contexto.Request.Cookies[Cookie] is string identificador) memoria.Remove(identificador);
        contexto.Response.Cookies.Delete(Cookie, Opciones());
    }
}
