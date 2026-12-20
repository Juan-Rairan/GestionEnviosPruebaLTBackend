using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;

public class ConsultarEnviosManejador : IConsultarEnvios
{
    private readonly IRepositorioConsultas _consultas;

    public ConsultarEnviosManejador(IRepositorioConsultas consultas)
    {
        _consultas = consultas;
    }

    public async Task<EnvioRegistrado> ConsultarEnvioAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        return await _consultas.ConsultarEnvioAsync(numeroRemesa, cancelacion)
            ?? throw new RecursoNoEncontradoExcepcion("No se encontró la remesa solicitada.");
    }

    public async Task<Remesa> ConsultarRemesaAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        EnvioRegistrado envio = await ConsultarEnvioAsync(numeroRemesa, cancelacion);
        DetalleVenta venta = envio.Venta;
        return new Remesa(numeroRemesa, venta.FechaRegistro, envio.Remitente, envio.Destinatario,
            venta.Peso, venta.Largo, venta.Ancho, venta.Alto, venta.Volumen, venta.ValorDeclarado);
    }

    public async Task<Factura> ConsultarFacturaAsync(long numeroRemesa, CancellationToken cancelacion)
    {
        EnvioRegistrado envio = await ConsultarEnvioAsync(numeroRemesa, cancelacion);
        DetalleVenta venta = envio.Venta;
        return new Factura(venta.NumeroFactura, numeroRemesa, venta.FechaRegistro, envio.Remitente,
            venta.ValorBruto, venta.PorcentajeRecargo, venta.ValorRecargo, venta.Subtotal,
            venta.PorcentajeIva, venta.ValorIva, venta.TotalPagar);
    }

    public Task<ReporteVentas> ConsultarVentasAsync(ConsultarVentasConsulta consulta, CancellationToken cancelacion)
        => _consultas.ConsultarVentasAsync(consulta, cancelacion);
}
