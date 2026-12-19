using System.Data;
using Dapper;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia.Repositorios;

internal class RepositorioCatalogos : IRepositorioCatalogos
{
    private readonly ConexionSql _conexionSql;

    public RepositorioCatalogos(ConexionSql conexionSql)
    {
        _conexionSql = conexionSql;
    }

    public Task<IReadOnlyList<ElementoCatalogo>> ConsultarCiudadesAsync(CancellationToken cancelacion)
    {
        return ConsultarCatalogoAsync("dbo.paConsultarCiudades", cancelacion);
    }

    public Task<IReadOnlyList<ElementoCatalogo>> ConsultarTiposDocumentoAsync(CancellationToken cancelacion)
    {
        return ConsultarCatalogoAsync("dbo.paConsultarTiposDocumento", cancelacion);
    }

    private async Task<IReadOnlyList<ElementoCatalogo>> ConsultarCatalogoAsync(
        string procedimiento,
        CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition consulta = new CommandDefinition(procedimiento,
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        IEnumerable<ElementoCatalogo> elementos = await conexion.QueryAsync<ElementoCatalogo>(consulta);
        return elementos.AsList();
    }
}
