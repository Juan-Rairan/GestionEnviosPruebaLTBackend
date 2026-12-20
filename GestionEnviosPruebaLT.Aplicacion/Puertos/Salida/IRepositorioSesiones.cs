namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public record CuentaUsuario(long IdUsuario, string Usuario, string ClaveHash);
public record SesionVigente(long IdUsuario, string Usuario, DateTime Expiracion);

public interface IRepositorioSesiones
{
    Task<CuentaUsuario?> ConsultarUsuarioAsync(string usuario, CancellationToken cancelacion);
    Task<string[]> ConsultarRolesAsync(long idUsuario, CancellationToken cancelacion);
    Task RegistrarSesionAsync(long idUsuario, byte[] hash, DateTime expiracion, CancellationToken cancelacion);
    Task<SesionVigente?> RotarTokenAsync(byte[] anterior, byte[] nuevo, CancellationToken cancelacion);
    Task CerrarSesionAsync(byte[] hash, CancellationToken cancelacion);
}
