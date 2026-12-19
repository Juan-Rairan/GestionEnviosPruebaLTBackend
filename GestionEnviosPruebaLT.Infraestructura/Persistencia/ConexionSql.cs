using Microsoft.Data.SqlClient;

namespace GestionEnviosPruebaLT.Infraestructura.Persistencia;

internal class ConexionSql
{
    private readonly string _cadenaConexion;

    public ConexionSql(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    public SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }
}
