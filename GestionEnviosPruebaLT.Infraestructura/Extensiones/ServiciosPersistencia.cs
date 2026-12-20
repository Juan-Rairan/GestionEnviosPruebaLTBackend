using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Infraestructura.Persistencia;
using GestionEnviosPruebaLT.Infraestructura.Persistencia.DatosIniciales;
using GestionEnviosPruebaLT.Infraestructura.Persistencia.Repositorios;
using GestionEnviosPruebaLT.Infraestructura.Seguridad;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace GestionEnviosPruebaLT.Infraestructura.Extensiones;

public static class ServiciosPersistencia
{
    public static void RegistrarPersistencia(this IServiceCollection servicios, string cadenaConexion)
    {
        servicios.AddSingleton(new ConexionSql(cadenaConexion));
        servicios.AddScoped<IPasswordHasher<string>, PasswordHasher<string>>();
        servicios.AddScoped<CargaInicial>();
        servicios.AddScoped<IRepositorioCatalogos, RepositorioCatalogos>();
        servicios.AddScoped<IRepositorioParametrosTarifarios, RepositorioParametrosTarifarios>();
        servicios.AddScoped<IRepositorioSesiones, RepositorioSesiones>();
        servicios.AddScoped<IRepositorioVentas, RepositorioVentas>();
        servicios.AddScoped<IRepositorioConsultas, RepositorioConsultas>();
        servicios.AddScoped<ISeguridadSesion, SeguridadSesion>();
    }

    public static async Task InicializarPersistenciaAsync(this IServiceProvider servicios,
        string claveOperador, string claveCoordinador, CancellationToken cancelacion)
    {
        await using AsyncServiceScope alcance = servicios.CreateAsyncScope();
        CargaInicial carga = alcance.ServiceProvider.GetRequiredService<CargaInicial>();
        await carga.CargarDatosInicialesAsync(claveOperador, claveCoordinador, cancelacion);
    }
}
