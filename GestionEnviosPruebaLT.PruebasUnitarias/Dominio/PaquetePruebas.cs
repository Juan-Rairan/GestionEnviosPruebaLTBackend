using GestionEnviosPruebaLT.Dominio.Excepciones;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Dominio;

public class PaquetePruebas
{
    public static TheoryData<decimal, decimal, decimal, decimal, decimal> DatosInvalidos => new()
    {
        { 0m, 1m, 1m, 1m, 100m },
        { -1m, 1m, 1m, 1m, 100m },
        { 1m, 0m, 1m, 1m, 100m },
        { 1m, 1m, -1m, 1m, 100m },
        { 1m, 1m, 1m, 0m, 100m },
        { 1.001m, 1m, 1m, 1m, 100m },
        { 1m, 0.001m, 1m, 1m, 100m },
        { 100_000_000m, 1m, 1m, 1m, 100m },
        { 1m, 1m, 1m, 1m, 0m },
        { 1m, 1m, 1m, 1m, -1m },
        { 1m, 1m, 1m, 1m, 0.99m }
    };

    [Theory]
    [MemberData(nameof(DatosInvalidos))]
    public void CrearPaquete_ConMedidasOValorInvalidos_DebeRechazarLaAdmision(
        decimal peso, decimal largo, decimal ancho, decimal alto, decimal valorDeclarado)
    {
        Assert.Throws<ReglaNegocioExcepcion>(() => new Paquete(peso, largo, ancho, alto, valorDeclarado));
    }

    [Fact]
    public void CalcularVolumen_ConCincoCentimetrosPorLado_DebeConservarSeisDecimales()
    {
        Paquete paquete = new Paquete(0.1m, 0.05m, 0.05m, 0.05m, 1_000m);

        Assert.Equal(0.000125m, paquete.Volumen);
    }
}
