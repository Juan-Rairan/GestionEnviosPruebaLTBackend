using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public interface IRepositorioConsultas
{
    Task<EnvioRegistrado?> ConsultarEnvioAsync(long numeroRemesa, CancellationToken cancelacion);
    Task<ReporteVentas> ConsultarVentasAsync(ConsultarVentasConsulta consulta, CancellationToken cancelacion);
}
