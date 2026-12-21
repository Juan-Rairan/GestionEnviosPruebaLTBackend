using DotNetEnv;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Extensiones;
using GestionEnviosPruebaLT.Infraestructura.Extensiones;

WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

string archivoEntorno = Path.Combine(constructor.Environment.ContentRootPath, ".env");
if (File.Exists(archivoEntorno))
{
    Env.NoClobber().Load(archivoEntorno);
    constructor.Configuration.AddEnvironmentVariables();
}

string nombreAplicacion = constructor.Configuration["NOMBRE_APLICACION"] ?? "GestionEnviosPruebaLT";
constructor.Services.RegistrarServiciosApi(nombreAplicacion);

constructor.Services.RegistrarSeguridad(constructor.Configuration);
constructor.Services.RegistrarPersistencia(constructor.Configuration.ObtenerConfiguracion("CADENA_CONEXION_SQL"));
constructor.Services.RegistrarCasosDeUso();

WebApplication aplicacion = constructor.Build();

await aplicacion.Services.InicializarPersistenciaAsync(
    aplicacion.Configuration.ObtenerConfiguracion("CLAVE_OPERADOR"),
    aplicacion.Configuration.ObtenerConfiguracion("CLAVE_COORDINADOR"),
    aplicacion.Lifetime.ApplicationStopping);

aplicacion.UseExceptionHandler();
aplicacion.UseStatusCodePages(contexto =>
{
    HttpContext contextoHttp = contexto.HttpContext;
    ProblemaApi problema = new ProblemaApi(contextoHttp, contextoHttp.Response.StatusCode);
    return problema.EscribirRespuestaAsync(contextoHttp.Response, contextoHttp.RequestAborted);
});

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.UseRouting();
aplicacion.UseCors();
aplicacion.UsarProteccionPortal();
aplicacion.UseAuthentication();
aplicacion.UseAuthorization();
aplicacion.MapControllers();
aplicacion.Run();
