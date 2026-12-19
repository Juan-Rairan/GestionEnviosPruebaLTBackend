namespace GestionEnviosPruebaLT.Api.Envoltorios;

public class RespuestaApi<T>
{
    public bool OperacionExitosa => true;
    public string Codigo { get; }
    public string Mensaje { get; }
    public string[] Errores => [];
    public T Resultado { get; }
    public int CodigoEstado { get; }

    public RespuestaApi(T resultado, MensajeApi? mensaje = null, int codigoEstado = StatusCodes.Status200OK)
    {
        mensaje ??= MensajeApi.OperacionExitosa;
        Codigo = mensaje.Codigo;
        Mensaje = mensaje.Texto;
        Resultado = resultado;
        CodigoEstado = codigoEstado;
    }
}
