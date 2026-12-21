using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.PruebasUnitarias;

internal static class TarifasDePrueba
{
    public static ParametrosTarifarios Crear(
        decimal tarifaBase = 45_000m,
        decimal pesoBase = 5m,
        decimal valorKilogramoAdicional = 2_000m,
        decimal volumenMaximo = 1.2m,
        decimal tasaIva = 0.19m,
        RangoRecargo[]? rangos = null)
    {
        return new ParametrosTarifarios(tarifaBase, pesoBase, valorKilogramoAdicional, volumenMaximo, tasaIva,
            rangos ?? [
                new RangoRecargo(100_000m, 0.01m),
                new RangoRecargo(500_000m, 0.015m),
                new RangoRecargo(750_000m, 0.025m),
                new RangoRecargo(1_000_000m, 0.03m),
                new RangoRecargo(1_500_000m, 0.04m)
            ]);
    }
}
