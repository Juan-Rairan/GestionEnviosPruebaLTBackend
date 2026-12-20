using System.Data;
using Dapper;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia.Repositorios;

internal class RepositorioConsultas : IRepositorioConsultas
{
    private readonly ConexionSql _conexionSql;

    public RepositorioConsultas(ConexionSql conexionSql)
    {
        _conexionSql = conexionSql;
    }

    public async Task<EnvioRegistrado?> ConsultarEnvioAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition consulta = new CommandDefinition("dbo.paConsultarEnvio", new { NumeroRemesa = numeroRemesa },
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        using SqlMapper.GridReader resultados = await conexion.QueryMultipleAsync(consulta);
        DetalleVenta? venta = await resultados.ReadSingleOrDefaultAsync<DetalleVenta>();
        if (venta is null)
        {
            return null;
        }

        IEnumerable<ParticipanteRegistrado> participantes = await resultados.ReadAsync<ParticipanteRegistrado>();
        return new EnvioRegistrado(venta,
            participantes.Single(persona => persona.Tipo == "REMITENTE"),
            participantes.Single(persona => persona.Tipo == "DESTINATARIO"));
    }

    public async Task<ReporteVentas> ConsultarVentasAsync(ConsultarVentasConsulta consulta, CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition procedimiento = new CommandDefinition("dbo.paConsultarVentas", new
        {
            consulta.Pagina,
            consulta.TamanoPagina,
            consulta.NumeroRemesa,
            consulta.Origen,
            consulta.Destino,
            Desde = InicioDiaColombiaUtc(consulta.Desde),
            HastaExclusivo = InicioDiaColombiaUtc(consulta.Hasta?.AddDays(1))
        }, commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);

        using SqlMapper.GridReader resultados = await conexion.QueryMultipleAsync(procedimiento);
        long total = await resultados.ReadSingleAsync<long>();
        IEnumerable<ResumenVenta> ventas = await resultados.ReadAsync<ResumenVenta>();
        return new ReporteVentas(consulta.Pagina, consulta.TamanoPagina, total, ventas.AsList());
    }

    private static DateTime? InicioDiaColombiaUtc(DateOnly? fecha)
    {
        return fecha?.ToDateTime(new TimeOnly(5, 0), DateTimeKind.Utc);
    }
}
