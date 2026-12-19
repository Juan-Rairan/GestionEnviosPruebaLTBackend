using System.Text.RegularExpressions;
using GestionEnviosPruebaLT.Dominio.Excepciones;

namespace GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

public class ParticipanteEnvio
{
    public DocumentoIdentidad Documento { get; }
    public string? PrimerNombre { get; }
    public string? SegundoNombre { get; }
    public string? PrimerApellido { get; }
    public string? SegundoApellido { get; }
    public string? RazonSocial { get; }
    public string CodigoCiudad { get; }
    public string Direccion { get; }
    public string Telefono { get; }

    public ParticipanteEnvio(
        DocumentoIdentidad documento,
        string codigoCiudad,
        string direccion,
        string telefono,
        string? primerNombre = null,
        string? segundoNombre = null,
        string? primerApellido = null,
        string? segundoApellido = null,
        string? razonSocial = null)
    {
        ArgumentNullException.ThrowIfNull(documento);

        if (codigoCiudad is null || !Regex.IsMatch(codigoCiudad, @"\A[0-9]{5}\z") ||
            telefono is null || !Regex.IsMatch(telefono, @"\A[0-9]{10}\z"))
        {
            throw new ReglaNegocioExcepcion("Se requiere el código de ciudad y un teléfono de diez dígitos.");
        }
        if (string.IsNullOrWhiteSpace(direccion) || !Regex.IsMatch(direccion, @"\A[\p{L}0-9 #.,-]{1,200}\z"))
        {
            throw new ReglaNegocioExcepcion("La dirección es obligatoria y debe tener un formato válido.");
        }

        Documento = documento;
        CodigoCiudad = codigoCiudad;
        Telefono = telefono;
        Direccion = direccion.Trim();

        if (documento.Tipo == "NIT")
        {
            if (string.IsNullOrWhiteSpace(razonSocial) || razonSocial.Length > 200)
            {
                throw new ReglaNegocioExcepcion("Para un NIT se requiere la razón social.");
            }
            RazonSocial = razonSocial.Trim();
            return;
        }

        PrimerNombre = ValidarNombre(primerNombre, true);
        SegundoNombre = ValidarNombre(segundoNombre, false);
        PrimerApellido = ValidarNombre(primerApellido, true);
        SegundoApellido = ValidarNombre(segundoApellido, false);
    }

    private static string? ValidarNombre(string? nombre, bool obligatorio)
    {
        if (string.IsNullOrWhiteSpace(nombre) && !obligatorio)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 100 ||
            !Regex.IsMatch(nombre.Trim(), @"\A\p{L}+( \p{L}+)*\z"))
        {
            throw new ReglaNegocioExcepcion(
                "Se requieren primer nombre y primer apellido. Solo se permiten letras y espacios.");
        }

        return nombre.Trim();
    }
}
