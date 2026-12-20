using System.Globalization;
using System.Text.Json.Serialization;
using Asp.Versioning;
using FluentValidation;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Excepciones;
using GestionEnviosPruebaLT.Api.Validadores;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace GestionEnviosPruebaLT.Api.Extensiones;

public static class ServiciosApi
{
    public static void RegistrarServiciosApi(this IServiceCollection servicios, string nombreAplicacion)
    {
        servicios.AddExceptionHandler<ManejadorGlobalExcepciones>();
        servicios.AddProblemDetails();
        ValidatorOptions.Global.LanguageManager.Culture = CultureInfo.GetCultureInfo("es");
        servicios.AddValidatorsFromAssemblyContaining<FiltroValidacion>();
        servicios.AddControllers(opciones => opciones.Filters.Add<FiltroValidacion>())
            .AddJsonOptions(opciones =>
            {
                opciones.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict;
                opciones.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
            })
            .ConfigureApiBehaviorOptions(opciones =>
            {
                opciones.SuppressMapClientErrors = true;
                opciones.InvalidModelStateResponseFactory = CrearRespuestaDatosInvalidos;
            });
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
            opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Pegue el token de acceso obtenido al iniciar sesión."
            });
            opciones.OperationFilter<DocumentacionOperaciones>();
            opciones.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = nombreAplicacion,
                Version = "v1"
            });
        });
    }

    private static IActionResult CrearRespuestaDatosInvalidos(ActionContext contexto)
    {
        string[] errores = contexto.ModelState
            .Where(campo => campo.Value?.Errors.Count > 0)
            .Select(campo => string.IsNullOrEmpty(campo.Key) || campo.Key == "$"
                ? "El cuerpo de la solicitud es obligatorio y debe contener JSON válido."
                : $"El campo {campo.Key} es obligatorio o tiene un formato incorrecto.")
            .ToArray();

        ProblemaApi problema = new ProblemaApi(contexto.HttpContext, 400, errores: errores);
        return new BadRequestObjectResult(problema);
    }
}
