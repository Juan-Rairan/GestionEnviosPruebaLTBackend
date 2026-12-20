using System.Data;
using Dapper;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia.Repositorios;

internal class RepositorioSesiones : IRepositorioSesiones
{
    private readonly ConexionSql _conexionSql;

    public RepositorioSesiones(ConexionSql conexionSql)
    {
        _conexionSql = conexionSql;
    }

    public async Task<CuentaUsuario?> ConsultarUsuarioAsync(string usuario, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition consulta = new CommandDefinition("dbo.paConsultarUsuario", new { Usuario = usuario },
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        return await conexion.QuerySingleOrDefaultAsync<CuentaUsuario>(consulta);
    }

    public async Task<string[]> ConsultarRolesAsync(long idUsuario, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition consulta = new CommandDefinition("dbo.paConsultarRolesUsuario", new { IdUsuario = idUsuario },
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        IEnumerable<string> roles = await conexion.QueryAsync<string>(consulta);
        return roles.ToArray();
    }

    public async Task RegistrarSesionAsync(long idUsuario, byte[] hash, DateTime expiracion, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition registro = new CommandDefinition("dbo.paRegistrarSesion",
            new { IdUsuario = idUsuario, Hash = hash, Expiracion = expiracion },
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        await conexion.ExecuteAsync(registro);
    }

    public async Task<SesionVigente?> RotarTokenAsync(byte[] anterior, byte[] nuevo, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition rotacion = new CommandDefinition("dbo.paRenovarSesion",
            new { HashAnterior = anterior, HashNuevo = nuevo },
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        SesionVigente? sesion = await conexion.QuerySingleOrDefaultAsync<SesionVigente>(rotacion);
        return sesion is null ? null : sesion with { Expiracion = DateTime.SpecifyKind(sesion.Expiracion, DateTimeKind.Utc) };
    }

    public async Task CerrarSesionAsync(byte[] hash, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition cierre = new CommandDefinition("dbo.paCerrarSesion", new { Hash = hash },
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        await conexion.ExecuteAsync(cierre);
    }
}
