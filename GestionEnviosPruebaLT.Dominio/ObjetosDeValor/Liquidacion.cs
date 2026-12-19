namespace GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

public record Liquidacion(decimal ValorBruto, decimal PorcentajeRecargo, decimal ValorRecargo,
    decimal PorcentajeIva, decimal ValorIva)
{
    public decimal Subtotal => ValorBruto + ValorRecargo;
    public decimal TotalPagar => Subtotal + ValorIva;
}
