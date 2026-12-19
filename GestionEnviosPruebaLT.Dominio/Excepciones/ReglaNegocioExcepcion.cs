namespace GestionEnviosPruebaLT.Dominio.Excepciones;

public class ReglaNegocioExcepcion : Exception
{
    public ReglaNegocioExcepcion(string mensaje) : base(mensaje) { }
}
