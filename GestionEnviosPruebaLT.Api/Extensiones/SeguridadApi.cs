using GestionEnviosPruebaLT.Infraestructura.Seguridad;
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

        servicios.AddSingleton(opciones);
        servicios.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(autenticacion =>
        {
            autenticacion.MapInboundClaims = false;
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
}
