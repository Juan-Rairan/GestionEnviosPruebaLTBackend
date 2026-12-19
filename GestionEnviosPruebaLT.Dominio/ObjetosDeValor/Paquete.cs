using GestionEnviosPruebaLT.Dominio.Excepciones;

namespace GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

public class Paquete
{
    public decimal Peso { get; }
    public decimal Largo { get; }
    public decimal Ancho { get; }
    public decimal Alto { get; }
    public decimal ValorDeclarado { get; }
    public decimal Volumen => Largo * Ancho * Alto;

    public Paquete(decimal peso, decimal largo, decimal ancho, decimal alto, decimal valorDeclarado)
    {
        ValidarMedida(peso, "peso");
        ValidarMedida(largo, "largo");
        ValidarMedida(ancho, "ancho");
        ValidarMedida(alto, "alto");

        if (valorDeclarado <= 0 || decimal.Truncate(valorDeclarado) != valorDeclarado)
        {
            throw new ReglaNegocioExcepcion("El valor declarado debe ser un número entero positivo en pesos.");
        }

        Peso = peso;
        Largo = largo;
        Ancho = ancho;
        Alto = alto;
        ValorDeclarado = valorDeclarado;
    }

    private static void ValidarMedida(decimal medida, string nombre)
    {
        if (medida <= 0 || medida >= 100_000_000m || decimal.Round(medida, 2) != medida)
        {
            throw new ReglaNegocioExcepcion($"El {nombre} debe ser positivo y tener hasta ocho enteros y dos decimales.");
        }
    }
}
