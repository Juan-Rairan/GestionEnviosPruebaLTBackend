using System.Text.RegularExpressions;
using GestionEnviosPruebaLT.Dominio.Excepciones;

namespace GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

public class DocumentoIdentidad
{
    public string Tipo { get; }
    public string Numero { get; }
    public int? DigitoVerificacion { get; }

    public DocumentoIdentidad(string tipo, string numero, int? digitoVerificacion = null)
    {
        Tipo = tipo?.ToUpperInvariant() ?? string.Empty;
        Numero = numero ?? string.Empty;
        DigitoVerificacion = digitoVerificacion;

        bool formatoValido = Tipo switch
        {
            "CC" => Regex.IsMatch(Numero, @"\A[0-9]{3,10}\z"),
            "CE" => Regex.IsMatch(Numero, @"\A[A-Za-z0-9]{3,15}\z"),
            "PASAPORTE" => Regex.IsMatch(Numero, @"\A[A-Za-z0-9]{3,20}\z"),
            "NIT" => Regex.IsMatch(Numero, @"\A[0-9]{9}\z"),
            _ => false
        };

        if (!formatoValido)
        {
            throw new ReglaNegocioExcepcion("El documento no corresponde al tipo indicado.");
        }
        if (Tipo == "NIT" && digitoVerificacion != CalcularDigitoVerificacion(Numero))
        {
            throw new ReglaNegocioExcepcion("El dígito de verificación del NIT es incorrecto.");
        }
        if (Tipo != "NIT" && digitoVerificacion.HasValue)
        {
            throw new ReglaNegocioExcepcion("El dígito de verificación solo aplica al NIT.");
        }
    }

    private static int CalcularDigitoVerificacion(string numero)
    {
        int[] factores = [41, 37, 29, 23, 19, 17, 13, 7, 3];
        int suma = 0;
        for (int posicion = 0; posicion < numero.Length; posicion++)
        {
            suma += (numero[posicion] - '0') * factores[posicion];
        }
        int residuo = suma % 11;
        return residuo < 2 ? residuo : 11 - residuo;
    }
}
