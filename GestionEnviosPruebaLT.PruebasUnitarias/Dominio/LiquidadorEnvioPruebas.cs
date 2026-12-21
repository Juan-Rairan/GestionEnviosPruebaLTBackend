using GestionEnviosPruebaLT.Dominio.Excepciones;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;
using GestionEnviosPruebaLT.Dominio.Servicios;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Dominio;

public class LiquidadorEnvioPruebas
{
    private readonly ParametrosTarifarios _tarifas = TarifasDePrueba.Crear();

    [Fact]
    public void CalcularLiquidacion_ConEnvioEstandar_DebeCobrar54085PesosCon50Centavos()
    {
        Paquete paquete = new Paquete(4m, 0.4m, 0.3m, 0.2m, 80_000m);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas);

        Assert.Equal(0.024m, paquete.Volumen);
        Assert.Equal(new Liquidacion(45_000m, 0.01m, 450m, 0.19m, 8_635.50m), resultado);
        Assert.Equal(45_450m, resultado.Subtotal);
        Assert.Equal(54_085.50m, resultado.TotalPagar);
    }

    [Fact]
    public void CalcularLiquidacion_ConEnvioIntermedio_DebeCobrar62207PesosCon25Centavos()
    {
        Paquete paquete = new Paquete(8m, 0.5m, 0.5m, 0.4m, 600_000m);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas);

        Assert.Equal(0.1m, paquete.Volumen);
        Assert.Equal(new Liquidacion(51_000m, 0.025m, 1_275m, 0.19m, 9_932.25m), resultado);
        Assert.Equal(52_275m, resultado.Subtotal);
        Assert.Equal(62_207.25m, resultado.TotalPagar);
    }

    [Fact]
    public void CalcularLiquidacion_ConEnvioPesado_DebeCobrar80444Pesos()
    {
        Paquete paquete = new Paquete(15m, 1m, 1m, 1m, 1_200_000m);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas);

        Assert.Equal(1m, paquete.Volumen);
        Assert.Equal(new Liquidacion(65_000m, 0.04m, 2_600m, 0.19m, 12_844m), resultado);
        Assert.Equal(67_600m, resultado.Subtotal);
        Assert.Equal(80_444m, resultado.TotalPagar);
    }

    public static TheoryData<decimal, decimal> PesosYValoresBrutos => new()
    {
        { 0.01m, 45_000m }, { 4.99m, 45_000m }, { 5m, 45_000m },
        { 5.01m, 45_000m }, { 5.49m, 45_000m }, { 5.50m, 47_000m },
        { 5.51m, 47_000m }, { 6.50m, 49_000m }
    };

    [Theory]
    [MemberData(nameof(PesosYValoresBrutos))]
    public void CalcularLiquidacion_ConPesoFraccionado_DebeRedondearSoloElExceso(decimal peso, decimal esperado)
    {
        Paquete paquete = new Paquete(peso, 1m, 1m, 1m, 80_000m);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas);

        Assert.Equal(esperado, resultado.ValorBruto);
        Assert.Equal(peso, paquete.Peso);
    }

    public static TheoryData<decimal, decimal> LimitesDeRecargo => new()
    {
        { 1m, 0.01m }, { 100_000m, 0.01m },
        { 100_001m, 0.015m }, { 500_000m, 0.015m },
        { 500_001m, 0.025m }, { 750_000m, 0.025m },
        { 750_001m, 0.03m }, { 1_000_000m, 0.03m },
        { 1_000_001m, 0.04m }, { 1_500_000m, 0.04m }
    };

    [Theory]
    [MemberData(nameof(LimitesDeRecargo))]
    public void CalcularLiquidacion_EnLosLimites_DebeAplicarElRangoCorrecto(decimal declarado, decimal tasa)
    {
        Paquete paquete = new Paquete(5m, 1m, 1m, 1.2m, declarado);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas);

        Assert.Equal(tasa, resultado.PorcentajeRecargo);
        Assert.Equal(45_000m * tasa, resultado.ValorRecargo);
    }

    [Fact]
    public void CalcularLiquidacion_UnPesoSobreElTopeDeclarado_DebeRechazarLaVenta()
    {
        Paquete paquete = new Paquete(5m, 1m, 1m, 1m, 1_500_001m);

        Assert.Throws<ReglaNegocioExcepcion>(() => LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas));
    }

    public static TheoryData<decimal, decimal, decimal> DimensionesExcedidas => new()
    {
        { 1.5m, 1m, 0.9m }, { 1.21m, 1m, 1m }, { 1.01m, 1.19m, 1m }
    };

    [Theory]
    [MemberData(nameof(DimensionesExcedidas))]
    public void CalcularLiquidacion_CuandoExcedeElVolumen_DebeRechazarSinRedondear(
        decimal largo, decimal ancho, decimal alto)
    {
        Paquete paquete = new Paquete(1m, largo, ancho, alto, 1m);

        Assert.Throws<ReglaNegocioExcepcion>(() => LiquidadorEnvio.CalcularLiquidacion(paquete, _tarifas));
    }

    [Fact]
    public void CalcularLiquidacion_ConParametrosDistintos_DebeUsarLasTarifasYLimitesRecibidos()
    {
        ParametrosTarifarios tarifas = TarifasDePrueba.Crear(20_000m, 2.5m, 3_000m, 2m, 0.05m,
            [new RangoRecargo(2_000_000m, 0.10m)]);
        Paquete paquete = new Paquete(3m, 2m, 1m, 1m, 1_800_000m);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, tarifas);

        Assert.Equal(new Liquidacion(23_000m, 0.10m, 2_300m, 0.05m, 1_265m), resultado);
        Assert.Equal(26_565m, resultado.TotalPagar);
    }

    [Fact]
    public void CalcularLiquidacion_ConMedioCentavo_DebeRedondearElRecargoAntesDelIva()
    {
        ParametrosTarifarios tarifas = TarifasDePrueba.Crear(tarifaBase: 100.50m, tasaIva: 0.50m);
        Paquete paquete = new Paquete(1m, 1m, 1m, 1m, 1m);

        Liquidacion resultado = LiquidadorEnvio.CalcularLiquidacion(paquete, tarifas);

        Assert.Equal(1.01m, resultado.ValorRecargo);
        Assert.Equal(50.76m, resultado.ValorIva);
        Assert.Equal(152.27m, resultado.TotalPagar);
    }
}
