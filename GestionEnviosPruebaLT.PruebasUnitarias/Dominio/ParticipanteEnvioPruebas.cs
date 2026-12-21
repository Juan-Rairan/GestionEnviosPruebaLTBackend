using GestionEnviosPruebaLT.Dominio.Excepciones;
using GestionEnviosPruebaLT.Dominio.ObjetosDeValor;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Dominio;

public class ParticipanteEnvioPruebas
{
    [Theory]
    [InlineData("CC", "0012345678")]
    [InlineData("CE", "A00981")]
    [InlineData("PASAPORTE", "AZ01234")]
    public void CrearParticipante_ConPersonaNatural_DebeConservarIdentidadYDatosDeContacto(string tipo, string numero)
    {
        DocumentoIdentidad documento = new DocumentoIdentidad(tipo, numero);
        ParticipanteEnvio persona = new ParticipanteEnvio(documento, "05001", " Calle 5 # 8-30 ",
            "3000000000", " María José ", "  ", "De la Peña", "Muñoz");

        Assert.Equal(numero, persona.Documento.Numero);
        Assert.Equal("María José", persona.PrimerNombre);
        Assert.Null(persona.SegundoNombre);
        Assert.Equal("De la Peña", persona.PrimerApellido);
        Assert.Equal("Muñoz", persona.SegundoApellido);
        Assert.Equal("05001", persona.CodigoCiudad);
        Assert.Equal("Calle 5 # 8-30", persona.Direccion);
        Assert.Equal("3000000000", persona.Telefono);
    }

    [Theory]
    [InlineData("CC", "123A")]
    [InlineData("CC", "12345678901")]
    [InlineData("CC", "12345", 1)]
    [InlineData("CE", "A-78")]
    [InlineData("PASAPORTE", "AZ 123")]
    [InlineData("NIT", "900123456")]
    [InlineData("NIT", "900123456", 7)]
    [InlineData("NIT", "90012345", 8)]
    [InlineData("OTRO", "12345")]
    public void CrearDocumento_ConFormatoODigitoIncorrecto_DebeRechazarLaIdentificacion(
        string tipo, string numero, int? digito = null)
    {
        Assert.Throws<ReglaNegocioExcepcion>(() => new DocumentoIdentidad(tipo, numero, digito));
    }

    [Fact]
    public void CrearParticipante_ConNitValido_DebeIdentificarLaEmpresaPorRazonSocial()
    {
        DocumentoIdentidad nit = new DocumentoIdentidad("NIT", "900123456", 8);
        ParticipanteEnvio empresa = new ParticipanteEnvio(nit, "11001", "Carrera 5 # 3-20", "6010000000",
            razonSocial: " Distribuciones 2026 S.A.S. ");

        Assert.Equal(8, empresa.Documento.DigitoVerificacion);
        Assert.Equal("Distribuciones 2026 S.A.S.", empresa.RazonSocial);
        Assert.Null(empresa.PrimerNombre);
        Assert.Null(empresa.PrimerApellido);
    }

    [Fact]
    public void CrearParticipante_ConNitSinRazonSocial_DebeRechazarAunqueTengaNombres()
    {
        DocumentoIdentidad nit = new DocumentoIdentidad("NIT", "900123456", 8);

        Assert.Throws<ReglaNegocioExcepcion>(() => new ParticipanteEnvio(nit, "11001", "Calle 5",
            "6010000000", primerNombre: "Ana", primerApellido: "Ruiz"));
    }

    [Theory]
    [InlineData("", "Ruiz", "05001", "Calle 5", "3000000000")]
    [InlineData("Ana", " ", "05001", "Calle 5", "3000000000")]
    [InlineData("Ana3", "Ruiz", "05001", "Calle 5", "3000000000")]
    [InlineData("Ana", "Ruiz!", "05001", "Calle 5", "3000000000")]
    [InlineData("Ana", "Ruiz", "5001", "Calle 5", "3000000000")]
    [InlineData("Ana", "Ruiz", "05001", " ", "3000000000")]
    [InlineData("Ana", "Ruiz", "05001", "Calle <5>", "3000000000")]
    [InlineData("Ana", "Ruiz", "05001", "Calle 5", "300000000")]
    [InlineData("Ana", "Ruiz", "05001", "Calle 5", "300 000000")]
    [InlineData("Ana", "Ruiz", "05001", "Calle 5", "300000000A")]
    public void CrearParticipante_ConDatosInvalidos_DebeImpedirElRegistro(
        string nombre, string apellido, string ciudad, string direccion, string telefono)
    {
        DocumentoIdentidad documento = new DocumentoIdentidad("CC", "123456");

        Assert.Throws<ReglaNegocioExcepcion>(() => new ParticipanteEnvio(documento, ciudad, direccion,
            telefono, primerNombre: nombre, primerApellido: apellido));
    }
}
