using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;

public record Cotizacion(long VersionTarifas, decimal Volumen, Liquidacion Liquidacion);

public interface IConsultarAdmision
{
    Task<IReadOnlyList<ElementoCatalogo>> ConsultarCiudadesAsync(CancellationToken cancelacion);
    Task<IReadOnlyList<ElementoCatalogo>> ConsultarTiposDocumentoAsync(CancellationToken cancelacion);
    Task<ConfiguracionTarifaria> ConsultarTarifasAsync(CancellationToken cancelacion);
    Task<Cotizacion> CotizarEnvioAsync(DatosPaquete datos, CancellationToken cancelacion);
}
