using DotNetEnv;
using GestionEnviosPruebaLT.Api.Extensiones;

WebApplicationBuilder constructor = WebApplication.CreateBuilder(args);

string archivoEntorno = Path.Combine(constructor.Environment.ContentRootPath, "..", ".env");
if (File.Exists(archivoEntorno))
{
    Env.NoClobber().Load(archivoEntorno);
    constructor.Configuration.AddEnvironmentVariables();
}

string nombreAplicacion = constructor.Configuration["NOMBRE_APLICACION"] ?? "GestionEnviosPruebaLT";
constructor.Services.RegistrarServiciosApi(nombreAplicacion);

WebApplication aplicacion = constructor.Build();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.MapControllers();
aplicacion.Run();
