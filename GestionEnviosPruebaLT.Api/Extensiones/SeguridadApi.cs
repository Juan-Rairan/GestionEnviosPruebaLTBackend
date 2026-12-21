using GestionEnviosPruebaLT.Api.Controladores.V1;
using GestionEnviosPruebaLT.Api.Seguridad;
using GestionEnviosPruebaLT.Infraestructura.Seguridad;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace GestionEnviosPruebaLT.Api.Extensiones;

public static class SeguridadApi
{
    public const string OperarEnvios = "OperarEnvios";
    public const string ConsultarReportes = "ConsultarReportes";

    public static string ObtenerConfiguracion(this IConfiguration configuracion, string nombre)
    {
        string? valor = configuracion[nombre];
        return string.IsNullOrWhiteSpace(valor)
            ? throw new InvalidOperationException($"Falta configurar {nombre}.")
            : valor;
    }

    public static void RegistrarSeguridad(this IServiceCollection servicios, IConfiguration configuracion)
    {
        ConfiguracionJwt opciones = new ConfiguracionJwt(
            configuracion.ObtenerConfiguracion("JWT_CLAVE_FIRMA"),
            configuracion.ObtenerConfiguracion("JWT_EMISOR"),
            configuracion.ObtenerConfiguracion("JWT_AUDIENCIA"),
            configuracion.GetValue<int>("JWT_DURACION_MINUTOS"),
            configuracion.GetValue<int>("TOKEN_RENOVACION_DURACION_HORAS"));

        servicios.AddMemoryCache();
        servicios.AddSingleton<SesionesPortal>();
        servicios.AddSingleton(opciones);
        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(autenticacion =>
        {
            autenticacion.MapInboundClaims = false;
            autenticacion.Events.OnMessageReceived = contexto =>
            {
                if (contexto.Request.Headers.ContainsKey("X-Portal"))
                {
                    SesionesPortal sesiones = contexto.HttpContext.RequestServices.GetRequiredService<SesionesPortal>();
                    SesionesPortal.Entrada? entrada = sesiones.Buscar(contexto.HttpContext);
                    if (entrada is not null && contexto.Request.Headers["X-Usuario-Portal"] == Uri.EscapeDataString(entrada.Actual.Acceso.Usuario))
                        contexto.Token = entrada.Actual.Acceso.TokenAcceso;
                    if (contexto.Token is null) contexto.NoResult();
                }
                return Task.CompletedTask;
            };
            autenticacion.IncludeErrorDetails = false;
            autenticacion.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(opciones.ClaveFirma),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true,
                ValidIssuer = opciones.Emisor,
                ValidateAudience = true,
                ValidAudience = opciones.Audiencia,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                NameClaimType = "name",
                RoleClaimType = "role"
            };
        });

        servicios.AddAuthorizationBuilder()
            .AddPolicy(OperarEnvios, politica => politica.RequireRole("Operador", "Coordinador"))
            .AddPolicy(ConsultarReportes, politica => politica.RequireRole("Coordinador"));

        string origen = configuracion.ObtenerConfiguracion("ORIGEN_FRONTEND");
        servicios.AddCors(opcionesCors => opcionesCors.AddDefaultPolicy(politica => politica
            .WithOrigins(origen).WithMethods("GET", "POST").AllowAnyHeader().AllowCredentials()));
    }

    public static void UsarProteccionPortal(this WebApplication aplicacion)
    {
        string origen = aplicacion.Configuration.ObtenerConfiguracion("ORIGEN_FRONTEND");
        aplicacion.Use(async (contexto, continuar) =>
        {
            HttpRequest solicitud = contexto.Request;
            ControllerActionDescriptor? accion = contexto.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
            bool rutaPortal = accion?.ControllerTypeInfo.AsType() == typeof(PortalControlador);
            if (rutaPortal || solicitud.Headers.ContainsKey("X-Portal"))
            {
                // El encabezado exige preflight entre orígenes. Las escrituras además requieren el origen autorizado.
                if (solicitud.Headers["X-Portal"] != "1" || solicitud.Headers.ContainsKey("Authorization") ||
                    ((HttpMethods.IsPost(solicitud.Method) || solicitud.Headers.ContainsKey("Origin")) &&
                     solicitud.Headers.Origin != origen) || accion?.ControllerTypeInfo.AsType() == typeof(AutenticacionControlador))
                {
                    contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }
            }
            await continuar();
        });
    }
}
