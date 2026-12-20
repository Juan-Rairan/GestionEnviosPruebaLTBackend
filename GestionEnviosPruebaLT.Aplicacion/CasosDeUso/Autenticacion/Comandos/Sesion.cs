namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;

public record IniciarSesionComando(string Usuario, string Clave);

public record Acceso(string Usuario, string[] Roles, string TokenAcceso, DateTime Expiracion, DateTime ExpiracionSesion);

public record Sesion(Acceso Acceso, string TokenRenovacion, DateTime ExpiracionRenovacion);
