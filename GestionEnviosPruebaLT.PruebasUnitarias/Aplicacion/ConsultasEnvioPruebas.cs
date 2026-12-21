using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Aplicacion;

public class ConsultasEnvioPruebas
{
    private readonly HistorialEnMemoria _historial = new HistorialEnMemoria();
    private readonly ConsultarEnviosManejador _consultas;

    public ConsultasEnvioPruebas()
    {
        _consultas = new ConsultarEnviosManejador(_historial);
    }

    [Fact]
    public async Task ConsultarFactura_AlReimprimir_DebeConservarElTitularYLosImportesHistoricos()
    {
        Factura factura = await _consultas.ConsultarFacturaAsync(1_000_005, CancellationToken.None);

        Assert.Equal(1_000_005, factura.NumeroRemesa);
        Assert.Equal(1_000_012, factura.NumeroFactura);
        Assert.Equal("REMITENTE", factura.Titular.Tipo);
        Assert.Equal("Operaciones S.A.S.", factura.Titular.RazonSocial);
        Assert.Equal(30_000m, factura.ValorBruto);
        Assert.Equal(0.02m, factura.PorcentajeRecargo);
        Assert.Equal(600m, factura.ValorRecargo);
        Assert.Equal(30_600m, factura.Subtotal);
        Assert.Equal(0.05m, factura.PorcentajeIva);
        Assert.Equal(1_530m, factura.ValorIva);
        Assert.Equal(32_130m, factura.TotalPagar);
    }

    [Fact]
    public async Task ConsultarRemesa_ConEnvioExistente_DebeConservarLaRutaYElPesoReal()
    {
        Remesa remesa = await _consultas.ConsultarRemesaAsync(1_000_005, CancellationToken.None);

        Assert.Equal("Medellín", remesa.Remitente.Ciudad);
        Assert.Equal("Bogotá", remesa.Destinatario.Ciudad);
        Assert.Equal("Calle 2", remesa.Destinatario.Direccion);
        Assert.Equal(5.49m, remesa.Peso);
        Assert.Equal(0.4m, remesa.Largo);
        Assert.Equal(0.3m, remesa.Ancho);
        Assert.Equal(0.2m, remesa.Alto);
        Assert.Equal(0.024m, remesa.Volumen);
        Assert.Equal(50_000m, remesa.ValorDeclarado);
    }

    [Fact]
    public async Task ConsultarFactura_ConRemesaInexistente_DebeInformarQueNoSeEncontro()
    {
        await Assert.ThrowsAsync<RecursoNoEncontradoExcepcion>(() =>
            _consultas.ConsultarFacturaAsync(1_000_006, CancellationToken.None));
    }

    [Fact]
    public async Task ConsultarVentas_AlFiltrar_DebeConservarLosCriteriosYElTotalDeLaConsulta()
    {
        ConsultarVentasConsulta filtros = new ConsultarVentasConsulta
        {
            Pagina = 2,
            TamanoPagina = 10,
            Desde = new DateOnly(2026, 12, 1),
            Hasta = new DateOnly(2026, 12, 19),
            Origen = "05001",
            Destino = "11001"
        };

        ReporteVentas reporte = await _consultas.ConsultarVentasAsync(filtros, CancellationToken.None);

        Assert.NotNull(_historial.FiltrosRecibidos);
        Assert.Equal(filtros.Desde, _historial.FiltrosRecibidos.Desde);
        Assert.Equal(filtros.Hasta, _historial.FiltrosRecibidos.Hasta);
        Assert.Equal(filtros.Origen, _historial.FiltrosRecibidos.Origen);
        Assert.Equal(filtros.Destino, _historial.FiltrosRecibidos.Destino);
        Assert.Null(_historial.FiltrosRecibidos.NumeroRemesa);
        Assert.Equal(2, reporte.Pagina);
        Assert.Equal(10, reporte.TamanoPagina);
        Assert.Equal(11, reporte.TotalRegistros);
        ResumenVenta venta = Assert.Single(reporte.Ventas);
        Assert.Equal(1_000_005, venta.NumeroRemesa);
        Assert.Equal(1_000_012, venta.NumeroFactura);
        Assert.Equal(32_130m, venta.TotalPagar);
    }

    private class HistorialEnMemoria : IRepositorioConsultas
    {
        public ConsultarVentasConsulta? FiltrosRecibidos { get; private set; }

        private readonly EnvioRegistrado _envio = new EnvioRegistrado(
            new DetalleVenta(1_000_005, 1_000_012, new DateTimeOffset(2026, 12, 5, 15, 0, 0, TimeSpan.Zero), 5.49m, 0.4m, 0.3m, 0.2m,
                0.024m, 50_000m, 30_000m, 0.02m, 600m, 30_600m, 0.05m, 1_530m, 32_130m),
            new ParticipanteRegistrado("REMITENTE", "NIT", "900123456", 8, null, null, null, null,
                "Operaciones S.A.S.", "05001", "Medellín", "Calle 1", "3000000000"),
            new ParticipanteRegistrado("DESTINATARIO", "CC", "123456", null, "Ana", null, "Ruiz", null,
                null, "11001", "Bogotá", "Calle 2", "3000000001"));

        public Task<EnvioRegistrado?> ConsultarEnvioAsync(long numeroRemesa, CancellationToken cancelacion)
            => Task.FromResult(numeroRemesa == _envio.Venta.NumeroRemesa ? _envio : null);

        public Task<ReporteVentas> ConsultarVentasAsync(ConsultarVentasConsulta consulta, CancellationToken cancelacion)
        {
            FiltrosRecibidos = consulta;
            DetalleVenta venta = _envio.Venta;
            ResumenVenta fila = new ResumenVenta(venta.NumeroRemesa, venta.NumeroFactura, venta.FechaRegistro,
                _envio.Remitente.Ciudad, _envio.Remitente.Direccion, _envio.Destinatario.Ciudad,
                _envio.Destinatario.Direccion, venta.Peso, venta.ValorDeclarado, venta.TotalPagar);
            return Task.FromResult(new ReporteVentas(consulta.Pagina, consulta.TamanoPagina, 11, [fila]));
        }
    }
}
