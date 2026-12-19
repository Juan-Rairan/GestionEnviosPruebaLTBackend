using Asp.Versioning;
using Microsoft.OpenApi;

namespace GestionEnviosPruebaLT.Api.Extensiones;

public static class ServiciosApi
{
    public static void RegistrarServiciosApi(this IServiceCollection servicios, string nombreAplicacion)
    {
        servicios.AddControllers();
        servicios.AddHealthChecks();

        servicios.AddApiVersioning(opciones =>
        {
            opciones.ApiVersionReader = new UrlSegmentApiVersionReader();
            opciones.ReportApiVersions = true;
        })
        .AddMvc()
        .AddApiExplorer(opciones =>
        {
            opciones.GroupNameFormat = "'v'VVV";
            opciones.SubstituteApiVersionInUrl = true;
        });

        servicios.AddSwaggerGen(opciones =>
        {
            opciones.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = nombreAplicacion,
                Version = "v1"
            });
        });
    }
}
