using GestionEnviosPruebaLT.Dominio.Excepciones;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.Dominio.Servicios;

public static class LiquidadorEnvio
{
    public static Liquidacion CalcularLiquidacion(Paquete paquete, ParametrosTarifarios parametros)
    {
        if (paquete.Volumen > parametros.VolumenMaximo)
        {
            throw new ReglaNegocioExcepcion(
                $"El volumen del paquete supera el máximo de {parametros.VolumenMaximo:G29} m³.");
        }

        if (paquete.ValorDeclarado > parametros.ValorDeclaradoMaximo)
        {
            throw new ReglaNegocioExcepcion(
                $"El valor declarado supera el máximo de {parametros.ValorDeclaradoMaximo:G29} COP.");
        }

        decimal excesoPeso = Math.Max(0, paquete.Peso - parametros.PesoBase);
        decimal kilogramosAdicionales = decimal.Round(excesoPeso, 0, MidpointRounding.AwayFromZero);
        decimal valorBruto = RedondearImporte(
            parametros.TarifaBase + kilogramosAdicionales * parametros.ValorKilogramoAdicional);

        RangoRecargo rangoAplicable = parametros.Rangos.First(rango => paquete.ValorDeclarado <= rango.Hasta);
        decimal valorRecargo = RedondearImporte(valorBruto * rangoAplicable.Porcentaje);
        decimal valorIva = RedondearImporte((valorBruto + valorRecargo) * parametros.TasaIva);

        return new Liquidacion(valorBruto, rangoAplicable.Porcentaje, valorRecargo, parametros.TasaIva, valorIva);
    }

    private static decimal RedondearImporte(decimal importe)
    {
        return decimal.Round(importe, 2, MidpointRounding.AwayFromZero);
    }
}
