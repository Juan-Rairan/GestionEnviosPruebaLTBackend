using FluentValidation;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;

namespace GestionEnviosPruebaLT.Api.Validadores;

public class PaqueteValidador : AbstractValidator<DatosPaquete>
{
    public PaqueteValidador()
    {
        RuleFor(datos => datos.Largo).GreaterThan(0).PrecisionScale(10, 2, true);
        RuleFor(datos => datos.Ancho).GreaterThan(0).PrecisionScale(10, 2, true);
        RuleFor(datos => datos.Alto).GreaterThan(0).PrecisionScale(10, 2, true);
        RuleFor(datos => datos.Peso).GreaterThan(0).PrecisionScale(10, 2, true);
        RuleFor(datos => datos.ValorDeclarado).GreaterThan(0).PrecisionScale(16, 0, true);
    }
}

public class ParticipanteValidador : AbstractValidator<DatosParticipante>
{
    public ParticipanteValidador()
    {
        RuleFor(datos => datos.TipoDocumento).NotEmpty().Matches(@"\A(CC|CE|NIT|PASAPORTE)\z");
        RuleFor(datos => datos.NumeroDocumento).NotEmpty().MaximumLength(20);
        RuleFor(datos => datos.CodigoCiudad).NotEmpty().Matches(@"\A[0-9]{5}\z");
        RuleFor(datos => datos.Telefono).NotEmpty().Matches(@"\A[0-9]{10}\z");
        RuleFor(datos => datos.Direccion).NotEmpty().MaximumLength(200).Matches(@"\A[\p{L}0-9 #.,-]+\z");
        When(datos => datos.TipoDocumento == "NIT", () =>
        {
            RuleFor(datos => datos.NumeroDocumento).Matches(@"\A[0-9]{9}\z");
            RuleFor(datos => datos.DigitoVerificacion).NotNull().InclusiveBetween(0, 9);
            RuleFor(datos => datos.RazonSocial).NotEmpty().MaximumLength(200)
                .Matches(@"\A[\p{L}0-9 &.,'()/-]+\z");
        }).Otherwise(() =>
        {
            RuleFor(datos => datos.DigitoVerificacion).Null();
            RuleFor(datos => datos.NumeroDocumento).Matches(@"\A[0-9]{3,10}\z")
                .When(datos => datos.TipoDocumento == "CC");
            RuleFor(datos => datos.NumeroDocumento).Matches(@"\A[A-Za-z0-9]{3,15}\z")
                .When(datos => datos.TipoDocumento == "CE");
            RuleFor(datos => datos.NumeroDocumento).Matches(@"\A[A-Za-z0-9]{3,20}\z")
                .When(datos => datos.TipoDocumento == "PASAPORTE");
            RuleFor(datos => datos.PrimerNombre).NotEmpty().MaximumLength(100).Matches(@"\A[\p{L} ]+\z");
            RuleFor(datos => datos.PrimerApellido).NotEmpty().MaximumLength(100).Matches(@"\A[\p{L} ]+\z");
            RuleFor(datos => datos.SegundoNombre).MaximumLength(100).Matches(@"\A[\p{L} ]*\z");
            RuleFor(datos => datos.SegundoApellido).MaximumLength(100).Matches(@"\A[\p{L} ]*\z");
        });
    }
}

public class RegistrarEnvioValidador : AbstractValidator<RegistrarEnvioComando>
{
    public RegistrarEnvioValidador(IValidator<DatosParticipante> participante, IValidator<DatosPaquete> paquete)
    {
        RuleFor(datos => datos.Remitente).NotNull().SetValidator(participante);
        RuleFor(datos => datos.Destinatario).NotNull().SetValidator(participante);
        RuleFor(datos => datos.Paquete).NotNull().SetValidator(paquete);
        RuleFor(datos => datos.VersionTarifas).GreaterThan(0);
    }
}

public class ConsultarVentasValidador : AbstractValidator<ConsultarVentasConsulta>
{
    public ConsultarVentasValidador()
    {
        RuleFor(consulta => consulta.Pagina).GreaterThan(0);
        RuleFor(consulta => consulta.TamanoPagina).InclusiveBetween(1, 100);
        RuleFor(consulta => consulta.NumeroRemesa).GreaterThan(0);
        RuleFor(consulta => consulta.Origen).Matches(@"\A[0-9]{5}\z");
        RuleFor(consulta => consulta.Destino).Matches(@"\A[0-9]{5}\z");
        RuleFor(consulta => consulta.Hasta).LessThan(DateOnly.MaxValue);
        RuleFor(consulta => consulta.Desde).GreaterThanOrEqualTo(new DateOnly(1753, 1, 1));
        RuleFor(consulta => consulta.Hasta).GreaterThanOrEqualTo(new DateOnly(1753, 1, 1));
        RuleFor(consulta => consulta.Desde).LessThanOrEqualTo(consulta => consulta.Hasta)
            .When(consulta => consulta.Hasta.HasValue);
    }
}
