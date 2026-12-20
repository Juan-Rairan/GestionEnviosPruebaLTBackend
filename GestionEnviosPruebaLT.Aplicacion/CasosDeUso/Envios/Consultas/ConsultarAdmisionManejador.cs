using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;
using GestionEnviosPruebaLT.Dominio.Servicios;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;

public class ConsultarAdmisionManejador : IConsultarAdmision
{
    private readonly IRepositorioCatalogos _catalogos;
    private readonly IRepositorioParametrosTarifarios _tarifas;

    public ConsultarAdmisionManejador(IRepositorioCatalogos catalogos, IRepositorioParametrosTarifarios tarifas)
    {
        _catalogos = catalogos;
        _tarifas = tarifas;
    }

    public Task<IReadOnlyList<ElementoCatalogo>> ConsultarCiudadesAsync(CancellationToken cancelacion)
        => _catalogos.ConsultarCiudadesAsync(cancelacion);

    public Task<IReadOnlyList<ElementoCatalogo>> ConsultarTiposDocumentoAsync(CancellationToken cancelacion)
        => _catalogos.ConsultarTiposDocumentoAsync(cancelacion);

    public Task<ConfiguracionTarifaria> ConsultarTarifasAsync(CancellationToken cancelacion)
        => _tarifas.ConsultarTarifasVigentesAsync(cancelacion);

    public async Task<Cotizacion> CotizarEnvioAsync(DatosPaquete datos, CancellationToken cancelacion)
    {
        Paquete paquete = datos.CrearPaquete();
        ConfiguracionTarifaria vigente = await ConsultarTarifasAsync(cancelacion);
        Liquidacion liquidacion = LiquidadorEnvio.CalcularLiquidacion(paquete, vigente.Parametros);
        return new Cotizacion(vigente.Version, paquete.Volumen, liquidacion);
    }
}
