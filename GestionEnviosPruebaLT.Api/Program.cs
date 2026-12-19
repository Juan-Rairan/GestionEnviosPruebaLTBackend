using DotNetEnv;
using GestionEnviosPruebaLT.Api.Envoltorios;
using GestionEnviosPruebaLT.Api.Extensiones;
using GestionEnviosPruebaLT.Infraestructura.Extensiones;

WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

string archivoEntorno = Path.Combine(constructor.Environment.ContentRootPath, "..", ".env");
if (File.Exists(archivoEntorno))
{
    Env.NoClobber().Load(archivoEntorno);
    constructor.Configuration.AddEnvironmentVariables();
}

string nombreAplicacion = constructor.Configuration["NOMBRE_APLICACION"] ?? "GestionEnviosPruebaLT";
constructor.Services.RegistrarServiciosApi(nombreAplicacion);

string? cadenaConexion = constructor.Configuration["CADENA_CONEXION_SQL"];
if (!string.IsNullOrWhiteSpace(cadenaConexion))
{
    constructor.Services.RegistrarPersistencia(cadenaConexion);
}
else if (!constructor.Environment.IsDevelopment())
{
    throw new InvalidOperationException("Falta configurar CADENA_CONEXION_SQL.");
}

WebApplication aplicacion = constructor.Build();

if (!string.IsNullOrWhiteSpace(cadenaConexion))
{
    await aplicacion.Services.InicializarPersistenciaAsync(
        aplicacion.Configuration["CLAVE_OPERADOR"] ?? string.Empty,
        aplicacion.Configuration["CLAVE_COORDINADOR"] ?? string.Empty,
        aplicacion.Lifetime.ApplicationStopping);
}
else
{
    aplicacion.Logger.LogWarning("Desarrollo sin conexión a SQL Server. No se ejecutó la carga inicial.");
}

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

aplicacion.MapControllers();
aplicacion.Run();
