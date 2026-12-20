using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;

public class GestorSesiones : IGestionarSesiones
{
    private readonly IRepositorioSesiones _sesiones;
    private readonly ISeguridadSesion _seguridad;

    public GestorSesiones(IRepositorioSesiones sesiones, ISeguridadSesion seguridad)
    {
        _sesiones = sesiones;
        _seguridad = seguridad;
    }

    public async Task<Sesion> IniciarSesionAsync(IniciarSesionComando comando, CancellationToken cancelacion)
    {
        CuentaUsuario? cuenta = await _sesiones.ConsultarUsuarioAsync(comando.Usuario, cancelacion);
        if (cuenta is null || !_seguridad.VerificarClave(cuenta, comando.Clave))
        {
            throw new CredencialesInvalidasExcepcion();
        }

        string[] roles = await _sesiones.ConsultarRolesAsync(cuenta.IdUsuario, cancelacion);
        string token = _seguridad.GenerarTokenRenovacion();
        DateTime expiracion = _seguridad.CalcularExpiracionSesion();
        SesionVigente sesion = new SesionVigente(cuenta.IdUsuario, cuenta.Usuario, expiracion);
        Acceso acceso = _seguridad.GenerarAcceso(sesion, roles);
        await _sesiones.RegistrarSesionAsync(cuenta.IdUsuario, _seguridad.CalcularHash(token), expiracion, cancelacion);
        return new Sesion(acceso, token, expiracion);
    }

    public async Task<Sesion?> RenovarSesionAsync(string tokenRenovacion, CancellationToken cancelacion)
    {
        string nuevoToken = _seguridad.GenerarTokenRenovacion();
        SesionVigente? sesion = await _sesiones.RotarTokenAsync(
            _seguridad.CalcularHash(tokenRenovacion),
            _seguridad.CalcularHash(nuevoToken),
            cancelacion);

        if (sesion is null || sesion.Expiracion <= DateTime.UtcNow.AddSeconds(1))
        {
            return null;
        }

        string[] roles = await _sesiones.ConsultarRolesAsync(sesion.IdUsuario, cancelacion);
        return new Sesion(_seguridad.GenerarAcceso(sesion, roles), nuevoToken, sesion.Expiracion);
    }

    public Task CerrarSesionAsync(string tokenRenovacion, CancellationToken cancelacion)
    {
        return _sesiones.CerrarSesionAsync(_seguridad.CalcularHash(tokenRenovacion), cancelacion);
    }
}
