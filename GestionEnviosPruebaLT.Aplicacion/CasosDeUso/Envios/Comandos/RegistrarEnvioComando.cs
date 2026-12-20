using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;

public record DatosPaquete(decimal Peso, decimal Largo, decimal Ancho, decimal Alto, decimal ValorDeclarado)
{
    public Paquete CrearPaquete() => new Paquete(Peso, Largo, Ancho, Alto, ValorDeclarado);
}

public record DatosParticipante(
    string TipoDocumento,
    string NumeroDocumento,
    string CodigoCiudad,
    string Direccion,
    string Telefono,
    int? DigitoVerificacion = null,
    string? PrimerNombre = null,
    string? SegundoNombre = null,
    string? PrimerApellido = null,
    string? SegundoApellido = null,
    string? RazonSocial = null)
{
    public ParticipanteEnvio CrearParticipante()
    {
        DocumentoIdentidad documento = new DocumentoIdentidad(TipoDocumento, NumeroDocumento, DigitoVerificacion);
        return new ParticipanteEnvio(documento, CodigoCiudad, Direccion, Telefono,
            PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, RazonSocial);
    }
}

public record RegistrarEnvioComando(
    DatosParticipante Remitente,
    DatosParticipante Destinatario,
    DatosPaquete Paquete,
    long VersionTarifas);

public record NumerosVenta(long NumeroRemesa, long NumeroFactura);
public record VentaRegistrada(long NumeroRemesa, long NumeroFactura, decimal Volumen, Liquidacion Liquidacion);
