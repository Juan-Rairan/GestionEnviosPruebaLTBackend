using System.Data;
using System.Text.Json;
using Dapper;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Dominio.Entidades;
using GestionEnviosPruebaLT.Dominio.Excepciones;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;
using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia.Repositorios;

internal class RepositorioVentas : IRepositorioVentas
{
    private readonly ConexionSql _conexionSql;

    public RepositorioVentas(ConexionSql conexionSql)
    {
        _conexionSql = conexionSql;
    }

    public async Task<NumerosVenta> RegistrarVentaAsync(
        Envio envio, long idUsuario, long versionTarifas, CancellationToken cancelacion)
    {
        DynamicParameters parametros = new DynamicParameters(envio.Paquete);
        parametros.AddDynamicParams(envio.Liquidacion);
        parametros.Add("IdUsuario", idUsuario);
        parametros.Add("VersionTarifas", versionTarifas);
        parametros.Add("Participantes", JsonSerializer.Serialize(new[]
        {
            PrepararParticipante("REMITENTE", envio.Remitente),
            PrepararParticipante("DESTINATARIO", envio.Destinatario)
        }));

        await using SqlConnection conexion = _conexionSql.CrearConexion();
        CommandDefinition registro = new CommandDefinition("dbo.paRegistrarVenta", parametros,
            commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
        try
        {
            return await conexion.QuerySingleAsync<NumerosVenta>(registro);
        }
        catch (SqlException excepcion) when (excepcion.Number == 51001)
        {
            throw new ConflictoExcepcion("Las tarifas cambiaron. Confirme nuevamente la cotización.");
        }
        catch (SqlException excepcion) when (excepcion.Number == 51003)
        {
            throw new ReglaNegocioExcepcion("La ciudad o el tipo de documento no está disponible.");
        }
    }

    private static object PrepararParticipante(string tipo, ParticipanteEnvio participante) => new
    {
        Tipo = tipo,
        participante.Documento,
        participante.PrimerNombre,
        participante.SegundoNombre,
        participante.PrimerApellido,
        participante.SegundoApellido,
        participante.RazonSocial,
        participante.CodigoCiudad,
        participante.Direccion,
        participante.Telefono
    };
}
