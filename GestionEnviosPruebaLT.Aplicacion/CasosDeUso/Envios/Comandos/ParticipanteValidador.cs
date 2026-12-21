using FluentValidation;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;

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
