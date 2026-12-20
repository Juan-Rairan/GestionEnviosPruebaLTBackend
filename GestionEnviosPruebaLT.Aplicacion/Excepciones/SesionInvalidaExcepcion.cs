namespace GestionEnviosPruebaLT.Aplicacion.Excepciones;

public class SesionInvalidaExcepcion : Exception
{
    public SesionInvalidaExcepcion() : base("Se requiere una sesión válida.") { }
}
