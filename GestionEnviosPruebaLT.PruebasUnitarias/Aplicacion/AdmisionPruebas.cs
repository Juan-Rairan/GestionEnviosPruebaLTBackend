using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Excepciones;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;
using GestionEnviosPruebaLT.Dominio.Entidades;
using GestionEnviosPruebaLT.Dominio.Excepciones;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Aplicacion;

public class AdmisionPruebas
{
    private readonly TarifasEnMemoria _tarifas = new TarifasEnMemoria();
    private readonly VentasEnMemoria _ventas = new VentasEnMemoria();
    private readonly RegistrarEnvioComando _solicitud = new RegistrarEnvioComando(
        new DatosParticipante("CC", "100000", "05001", "Calle 1 # 2-3", "3000000000",
            PrimerNombre: "María", PrimerApellido: "Díaz"),
        new DatosParticipante("NIT", "900123456", "11001", "Calle 10 # 2-3", "6010000000",
            DigitoVerificacion: 8, RazonSocial: "Distribuciones S.A.S."),
        new DatosPaquete(4m, 0.4m, 0.3m, 0.2m, 80_000m), 1);

    [Fact]
    public async Task ConsultarCatalogos_ParaRegistrarEnvio_DebeConservarCodigoDaneYCodigoDocumento()
    {
        ConsultarAdmisionManejador admision = new ConsultarAdmisionManejador(new CatalogosEnMemoria(), _tarifas);

        ElementoCatalogo ciudad = Assert.Single(await admision.ConsultarCiudadesAsync(CancellationToken.None));
        ElementoCatalogo documento = Assert.Single(await admision.ConsultarTiposDocumentoAsync(CancellationToken.None));

        Assert.Equal("05001", ciudad.Codigo);
        Assert.Equal("Medellín", ciudad.Nombre);
        Assert.Equal("CC", documento.Codigo);
    }

    [Fact]
    public async Task CotizarEnvio_AlModificarLasTarifas_DebeReflejarLaNuevaVersionSinReiniciar()
    {
        ConsultarAdmisionManejador admision = new ConsultarAdmisionManejador(new CatalogosEnMemoria(), _tarifas);

        Cotizacion inicial = await admision.CotizarEnvioAsync(_solicitud.Paquete, CancellationToken.None);
        _tarifas.Vigente = new ConfiguracionTarifaria(TarifasDePrueba.Crear(tarifaBase: 50_000m), 2);
        Cotizacion actual = await admision.CotizarEnvioAsync(_solicitud.Paquete, CancellationToken.None);

        Assert.Equal(1, inicial.VersionTarifas);
        Assert.Equal(54_085.50m, inicial.Liquidacion.TotalPagar);
        Assert.Equal(2, actual.VersionTarifas);
        Assert.Equal(60_095m, actual.Liquidacion.TotalPagar);
        Assert.Equal(0.024m, actual.Volumen);
    }

    [Fact]
    public async Task RegistrarEnvio_ConTarifaDesactualizada_DebePedirConfirmacionSinGuardarLaVenta()
    {
        RegistrarEnvioManejador registro = new RegistrarEnvioManejador(_tarifas, _ventas);
        _tarifas.Vigente = new ConfiguracionTarifaria(TarifasDePrueba.Crear(tasaIva: 0.05m), 2);

        await Assert.ThrowsAsync<ConflictoExcepcion>(() => registro.RegistrarEnvioAsync(_solicitud, 7, CancellationToken.None));

        Assert.Null(_ventas.EnvioGuardado);
    }

    [Fact]
    public async Task RegistrarEnvio_ConVentaConfirmada_DebeRecalcularYFacturarAlRemitente()
    {
        RegistrarEnvioManejador registro = new RegistrarEnvioManejador(_tarifas, _ventas);
        _tarifas.Vigente = new ConfiguracionTarifaria(TarifasDePrueba.Crear(tarifaBase: 50_000m), 2);

        VentaRegistrada resultado = await registro.RegistrarEnvioAsync(
            _solicitud with { VersionTarifas = 2 }, 7, CancellationToken.None);

        Envio envio = Assert.IsType<Envio>(_ventas.EnvioGuardado);
        Assert.Same(envio.Remitente, envio.TitularFactura);
        Assert.Equal("100000", envio.TitularFactura.Documento.Numero);
        Assert.Equal("Distribuciones S.A.S.", envio.Destinatario.RazonSocial);
        Assert.Equal(7, _ventas.IdUsuario);
        Assert.Equal(2, _ventas.VersionTarifas);
        Assert.Equal(60_095m, envio.Liquidacion.TotalPagar);
        Assert.Equal(envio.Liquidacion, resultado.Liquidacion);
        Assert.Equal(0.024m, resultado.Volumen);
        Assert.Equal(1_000_001, resultado.NumeroRemesa);
        Assert.Equal(1_000_007, resultado.NumeroFactura);
    }

    [Fact]
    public async Task RegistrarEnvio_ConVolumenExcedido_NoDebeLlegarAlRepositorio()
    {
        RegistrarEnvioManejador registro = new RegistrarEnvioManejador(_tarifas, _ventas);
        RegistrarEnvioComando solicitud = _solicitud with { Paquete = new DatosPaquete(5m, 5m, 5m, 5m, 25_000m) };

        await Assert.ThrowsAsync<ReglaNegocioExcepcion>(() => registro.RegistrarEnvioAsync(solicitud, 7, CancellationToken.None));

        Assert.Null(_ventas.EnvioGuardado);
    }

    [Fact]
    public async Task RegistrarEnvio_ConMismaCiudadYDocumento_DebeConservarAmbasDirecciones()
    {
        RegistrarEnvioManejador registro = new RegistrarEnvioManejador(_tarifas, _ventas);
        DatosParticipante destino = _solicitud.Remitente with { Direccion = "Carrera 9 # 1-2" };

        await registro.RegistrarEnvioAsync(_solicitud with { Destinatario = destino }, 7, CancellationToken.None);

        Envio envio = Assert.IsType<Envio>(_ventas.EnvioGuardado);
        Assert.Equal(_solicitud.Remitente.Direccion, envio.Remitente.Direccion);
        Assert.Equal(destino.Direccion, envio.Destinatario.Direccion);
    }

    private class TarifasEnMemoria : IRepositorioParametrosTarifarios
    {
        public ConfiguracionTarifaria Vigente { get; set; } = new ConfiguracionTarifaria(TarifasDePrueba.Crear(), 1);

        public Task<ConfiguracionTarifaria> ConsultarTarifasVigentesAsync(CancellationToken cancelacion)
            => Task.FromResult(Vigente);
    }

    private class CatalogosEnMemoria : IRepositorioCatalogos
    {
        public Task<IReadOnlyList<ElementoCatalogo>> ConsultarCiudadesAsync(CancellationToken cancelacion)
            => Task.FromResult<IReadOnlyList<ElementoCatalogo>>([new ElementoCatalogo("05001", "Medellín")]);

        public Task<IReadOnlyList<ElementoCatalogo>> ConsultarTiposDocumentoAsync(CancellationToken cancelacion)
            => Task.FromResult<IReadOnlyList<ElementoCatalogo>>([new ElementoCatalogo("CC", "Cédula de ciudadanía")]);
    }

    private class VentasEnMemoria : IRepositorioVentas
    {
        public Envio? EnvioGuardado { get; private set; }
        public long IdUsuario { get; private set; }
        public long VersionTarifas { get; private set; }

        public Task<NumerosVenta> RegistrarVentaAsync(Envio envio, long idUsuario, long versionTarifas, CancellationToken cancelacion)
        {
            EnvioGuardado = envio;
            IdUsuario = idUsuario;
            VersionTarifas = versionTarifas;
            return Task.FromResult(new NumerosVenta(1_000_001, 1_000_007));
        }
    }
}
