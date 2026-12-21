using FluentValidation.TestHelper;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;

namespace GestionEnviosPruebaLT.PruebasUnitarias.Aplicacion;

public class ValidadoresPruebas
{
    private readonly DatosParticipante _persona = new DatosParticipante(
        "CC", "123456", "05001", "Calle 1 # 2-3", "3000000000", PrimerNombre: "María", PrimerApellido: "Díaz");

    [Fact]
    public void IniciarSesion_RechazaUsuarioVacioYClaveDemasiadoLarga()
    {
        IniciarSesionComando solicitud = new IniciarSesionComando(" ", new string('a', 257));
        TestValidationResult<IniciarSesionComando> resultado = new IniciarSesionValidador().TestValidate(solicitud);

        resultado.ShouldHaveValidationErrorFor(datos => datos.Usuario);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Clave);
    }

    [Theory]
    [InlineData("CC", "123456")]
    [InlineData("CE", "CE1234")]
    [InlineData("PASAPORTE", "AB1234")]
    public void RegistrarEnvio_AceptaPersonaYEmpresaSinExigirLosMismosCampos(string tipo, string numero)
    {
        DatosParticipante empresa = new DatosParticipante("NIT", "900123456", "11001", "Calle 2", "6010000000",
            DigitoVerificacion: 8, RazonSocial: "Distribuciones S.A.S.");
        RegistrarEnvioComando solicitud = new RegistrarEnvioComando(
            _persona with { TipoDocumento = tipo, NumeroDocumento = numero }, empresa,
            new DatosPaquete(4.25m, 0.4m, 0.3m, 0.2m, 80_000m), 1);
        RegistrarEnvioValidador validador = new RegistrarEnvioValidador(new ParticipanteValidador(), new PaqueteValidador());

        validador.TestValidate(solicitud).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void RegistrarEnvio_IdentificaErroresEnAmbosParticipantesYEnElPaquete()
    {
        RegistrarEnvioComando solicitud = new RegistrarEnvioComando(
            _persona with { Telefono = "123" }, _persona with { TipoDocumento = "NIT", NumeroDocumento = "900123456" },
            new DatosPaquete(0, 0.123m, 1, 1, 100.50m), 0);
        RegistrarEnvioValidador validador = new RegistrarEnvioValidador(new ParticipanteValidador(), new PaqueteValidador());

        TestValidationResult<RegistrarEnvioComando> resultado = validador.TestValidate(solicitud);

        resultado.ShouldHaveValidationErrorFor(datos => datos.Remitente.Telefono);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Destinatario.RazonSocial);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Destinatario.DigitoVerificacion);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Paquete.Peso);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Paquete.Largo);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Paquete.ValorDeclarado);
        resultado.ShouldHaveValidationErrorFor(datos => datos.VersionTarifas);
    }

    [Fact]
    public void ConsultarVentas_PermiteOmitirFiltrosYConsultarSoloDesdeUnaFecha()
    {
        ConsultarVentasValidador validador = new ConsultarVentasValidador();
        validador.TestValidate(new ConsultarVentasConsulta()).ShouldNotHaveAnyValidationErrors();
        validador.TestValidate(new ConsultarVentasConsulta { Desde = new DateOnly(2026, 12, 1), TamanoPagina = 100 })
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ConsultarVentas_RechazaRangoInvertidoYPaginacionInvalida()
    {
        ConsultarVentasConsulta consulta = new ConsultarVentasConsulta
        {
            Desde = new DateOnly(2026, 12, 2), Hasta = new DateOnly(2026, 12, 1), Pagina = 0, TamanoPagina = 101
        };
        TestValidationResult<ConsultarVentasConsulta> resultado = new ConsultarVentasValidador().TestValidate(consulta);

        resultado.ShouldHaveValidationErrorFor(datos => datos.Desde);
        resultado.ShouldHaveValidationErrorFor(datos => datos.Pagina);
        resultado.ShouldHaveValidationErrorFor(datos => datos.TamanoPagina);
    }
}
