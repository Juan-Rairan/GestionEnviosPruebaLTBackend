namespace GestionEnviosPruebaLT.Aplicacion.Excepciones;

public class CredencialesInvalidasExcepcion : Exception
{
    public CredencialesInvalidasExcepcion() : base("Las credenciales ingresadas son incorrectas.") { }
}
