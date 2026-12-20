using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;

public interface IGestionarSesiones
{
    Task<Sesion> IniciarSesionAsync(IniciarSesionComando comando, CancellationToken cancelacion);
    Task<Sesion?> RenovarSesionAsync(string tokenRenovacion, CancellationToken cancelacion);
    Task CerrarSesionAsync(string tokenRenovacion, CancellationToken cancelacion);
}
