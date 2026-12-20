namespace GestionEnviosPruebaLT.Infraestructura.Seguridad;

public class ConfiguracionJwt
{
    public byte[] ClaveFirma { get; }
    public string Emisor { get; }
    public string Audiencia { get; }
    public int MinutosAcceso { get; }
    public int HorasRenovacion { get; }

    public ConfiguracionJwt(string clave, string emisor, string audiencia, int minutosAcceso, int horasRenovacion)
    {
        ClaveFirma = Convert.FromBase64String(clave);
        if (ClaveFirma.Length < 32 || minutosAcceso <= 0 || horasRenovacion <= 0)
        {
            throw new InvalidOperationException("Revise la clave de firma y la duración de los tokens.");
        }

        Emisor = emisor;
        Audiencia = audiencia;
        MinutosAcceso = minutosAcceso;
        HorasRenovacion = horasRenovacion;
    }
}
