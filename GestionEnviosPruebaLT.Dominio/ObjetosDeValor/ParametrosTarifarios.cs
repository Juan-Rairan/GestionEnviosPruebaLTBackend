namespace GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

public class ParametrosTarifarios
{
    public decimal TarifaBase { get; }
    public decimal PesoBase { get; }
    public decimal ValorKilogramoAdicional { get; }
    public decimal VolumenMaximo { get; }
    public decimal ValorDeclaradoMaximo => Rangos[^1].Hasta;
    public decimal TasaIva { get; }
    public IReadOnlyList<RangoRecargo> Rangos { get; }

    public ParametrosTarifarios(
        decimal tarifaBase,
        decimal pesoBase,
        decimal valorKilogramoAdicional,
        decimal volumenMaximo,
        decimal tasaIva,
        IEnumerable<RangoRecargo> rangos)
    {
        if (tarifaBase <= 0 || pesoBase <= 0 || valorKilogramoAdicional < 0 || volumenMaximo <= 0 || tasaIva is < 0 or > 1)
        {
            throw new InvalidOperationException("Los parámetros de liquidación son inconsistentes.");
        }

        Rangos = rangos.ToList().AsReadOnly();
        if (Rangos.Count == 0)
        {
            throw new InvalidOperationException("No se configuraron rangos de recargo.");
        }

        decimal limiteAnterior = 0;
        foreach (RangoRecargo rango in Rangos)
        {
            if (rango.Hasta <= limiteAnterior || rango.Porcentaje is < 0 or > 1)
            {
                throw new InvalidOperationException(
                    "Los límites deben ser crecientes y las tasas deben estar entre 0 y 1.");
            }

            limiteAnterior = rango.Hasta;
        }

        TarifaBase = tarifaBase;
        PesoBase = pesoBase;
        ValorKilogramoAdicional = valorKilogramoAdicional;
        VolumenMaximo = volumenMaximo;
        TasaIva = tasaIva;
    }
}
