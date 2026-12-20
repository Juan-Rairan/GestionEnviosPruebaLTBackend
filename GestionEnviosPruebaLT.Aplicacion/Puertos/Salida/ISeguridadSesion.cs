using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public interface ISeguridadSesion
{
    bool VerificarClave(CuentaUsuario cuenta, string clave);
    string GenerarTokenRenovacion();
    byte[] CalcularHash(string token);
    DateTime CalcularExpiracionSesion();
    Acceso GenerarAcceso(SesionVigente sesion, string[] roles);
}
