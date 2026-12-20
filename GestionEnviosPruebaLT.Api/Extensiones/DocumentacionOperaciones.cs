using System.Text.Json.Nodes;
using GestionEnviosPruebaLT.Api.Envoltorios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace GestionEnviosPruebaLT.Api.Extensiones;

public class DocumentacionOperaciones : IOperationFilter
{
    public void Apply(OpenApiOperation operacion, OperationFilterContext contexto)
    {
        bool protegida = contexto.ApiDescription.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any();
        if (protegida)
        {
            operacion.Security = [new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", contexto.Document)] = []
            }];
            AgregarError(operacion, 403, MensajeApi.AccesoDenegado);
        }

        string ruta = contexto.ApiDescription.RelativePath ?? string.Empty;
        string accion = ruta.Split('/').Last(segmento => !segmento.StartsWith('{'));
        operacion.OperationId = accion;
        if (protegida || ruta.Contains("autenticacion"))
        {
            MensajeApi errorSesion = accion == "iniciarSesion" ? MensajeApi.CredencialesInvalidas : MensajeApi.SesionInvalida;
            AgregarError(operacion, 401, errorSesion);
            AgregarError(operacion, 400, MensajeApi.DatosInvalidos);
            AgregarError(operacion, 500, MensajeApi.ErrorInterno);
        }

        if (ruta.Contains("{numeroRemesa}"))
        {
            AgregarError(operacion, 404, MensajeApi.RecursoNoEncontrado);
        }

        if (accion == "registrarEnvio")
        {
            AgregarError(operacion, 409, MensajeApi.Conflicto);
        }

        if (accion is "registrarEnvio" or "cotizarEnvio")
        {
            AgregarError(operacion, 422, MensajeApi.ReglaIncumplida);
        }
    }

    private static void AgregarError(OpenApiOperation operacion, int estado, MensajeApi mensaje)
    {
        operacion.Responses ??= new OpenApiResponses();
        operacion.Responses[estado.ToString()] = new OpenApiResponse
        {
            Description = mensaje.Texto,
            Content = new Dictionary<string, OpenApiMediaType>
            {
                ["application/problem+json"] = new OpenApiMediaType
                {
                    Example = new JsonObject
                    {
                        ["type"] = $"urn:gestion-envios:{mensaje.Codigo}",
                        ["title"] = mensaje.Texto,
                        ["status"] = estado,
                        ["detail"] = mensaje.Texto,
                        ["codigo"] = mensaje.Codigo,
                        ["mensaje"] = mensaje.Texto,
                        ["codigoEstado"] = estado,
                        ["operacionExitosa"] = false,
                        ["errores"] = new JsonArray(mensaje.Texto),
                        ["resultado"] = null,
                        ["idSeguimiento"] = "solicitud-001"
                    }
                }
            }
        };
    }
}
