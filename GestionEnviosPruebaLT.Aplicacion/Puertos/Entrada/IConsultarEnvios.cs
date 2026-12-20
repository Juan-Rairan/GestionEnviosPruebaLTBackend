using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;

public interface IConsultarEnvios
{
    Task<EnvioRegistrado> ConsultarEnvioAsync(long numeroRemesa, CancellationToken cancelacion);
    Task<Remesa> ConsultarRemesaAsync(long numeroRemesa, CancellationToken cancelacion);
    Task<Factura> ConsultarFacturaAsync(long numeroRemesa, CancellationToken cancelacion);
    Task<ReporteVentas> ConsultarVentasAsync(ConsultarVentasConsulta consulta, CancellationToken cancelacion);
}
