using System.Data;
using Dapper;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;
using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia.Repositorios;

internal class RepositorioParametrosTarifarios : IRepositorioParametrosTarifarios
{
    private readonly ConexionSql _conexionSql;

    public RepositorioParametrosTarifarios(ConexionSql conexionSql)
    {
        _conexionSql = conexionSql;
    }

    public async Task<ConfiguracionTarifaria> ConsultarTarifasVigentesAsync(CancellationToken cancelacion)
    {
        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition consulta = new CommandDefinition("dbo.paConsultarParametros",
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        IEnumerable<Parametro> registros = await conexion.QueryAsync<Parametro>(consulta);
        Dictionary<string, decimal> valores = registros.ToDictionary(
            registro => registro.Codigo,
            registro => registro.Valor);

        List<RangoRecargo> rangos = [];
        int cantidadRangos = valores.Keys.Count(codigo => codigo.StartsWith("RANGO_") && codigo.EndsWith("_PORCENTAJE"));
        if (valores.Keys.Count(codigo => codigo.StartsWith("RANGO_") && codigo.EndsWith("_HASTA")) != cantidadRangos - 1)
        {
            throw new InvalidOperationException("La configuración de rangos está incompleta.");
        }

        for (int numero = 1; numero <= cantidadRangos; numero++)
        {
            string prefijo = $"RANGO_{numero:00}";
            decimal hasta = numero == cantidadRangos ? valores["VALOR_DECLARADO_MAXIMO"] : valores[$"{prefijo}_HASTA"];
            rangos.Add(new RangoRecargo(hasta, valores[$"{prefijo}_PORCENTAJE"]));
        }

        ParametrosTarifarios parametros = new ParametrosTarifarios(
            valores["TARIFA_BASE"],
            valores["PESO_BASE"],
            valores["VALOR_KILOGRAMO_ADICIONAL"],
            valores["VOLUMEN_MAXIMO"],
            valores["TASA_IVA"],
            rangos);

        return new ConfiguracionTarifaria(parametros, registros.Max(registro => registro.Version));
    }

    private record Parametro(string Codigo, decimal Valor, long Version);
}
