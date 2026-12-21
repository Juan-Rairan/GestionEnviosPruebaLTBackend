using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Dominio;

public class ParametrosTarifariosPruebas
{
    [Theory]
    [InlineData(0, 5, 2000, 1, 0)]
    [InlineData(45000, 0, 2000, 1, 0)]
    [InlineData(45000, 5, -1, 1, 0)]
    [InlineData(45000, 5, 2000, 0, 0)]
    [InlineData(45000, 5, 2000, 1, -1)]
    [InlineData(45000, 5, 2000, 1, 19)]
    public void CrearParametros_ConTarifasInconsistentes_DebeImpedirLaLiquidacion(
        int tarifa, int peso, int adicional, int volumen, int iva)
    {
        Assert.Throws<InvalidOperationException>(() => TarifasDePrueba.Crear(tarifa, peso, adicional, volumen, iva));
    }

    [Fact]
    public void CrearParametros_SinRangos_DebeRechazarLaConfiguracion()
    {
        Assert.Throws<InvalidOperationException>(() => TarifasDePrueba.Crear(rangos: []));
    }

    [Theory]
    [InlineData(100000, 0)]
    [InlineData(90000, 0)]
    [InlineData(200000, -1)]
    [InlineData(200000, 2)]
    public void CrearParametros_ConLimitesDesordenadosOTasasInvalidas_DebeRechazarLosRangos(int hasta, int tasa)
    {
        RangoRecargo[] rangos = [new RangoRecargo(100_000m, 0.01m), new RangoRecargo(hasta, tasa)];

        Assert.Throws<InvalidOperationException>(() => TarifasDePrueba.Crear(rangos: rangos));
    }
}
