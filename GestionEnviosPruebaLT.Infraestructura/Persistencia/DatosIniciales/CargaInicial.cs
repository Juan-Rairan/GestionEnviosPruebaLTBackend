using System.Data;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia.DatosIniciales;

internal class CargaInicial
{
    private readonly ConexionSql _conexionSql;
    private readonly IPasswordHasher<string> _generadorHash;

    public CargaInicial(ConexionSql conexionSql, IPasswordHasher<string> generadorHash)
    {
        _conexionSql = conexionSql;
        _generadorHash = generadorHash;
    }

    public async Task CargarDatosInicialesAsync(
        string claveOperador,
        string claveCoordinador,
        CancellationToken cancelacion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(claveOperador);
        ArgumentException.ThrowIfNullOrWhiteSpace(claveCoordinador);

        DynamicParameters parametros = new DynamicParameters();
        parametros.Add("HashOperador", _generadorHash.HashPassword("operador", claveOperador));
        parametros.Add("HashCoordinador", _generadorHash.HashPassword("coordinador", claveCoordinador));

        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition carga = new CommandDefinition("dbo.paCargarDatosIniciales", parametros,
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        await conexion.ExecuteAsync(carga);
    }
}
