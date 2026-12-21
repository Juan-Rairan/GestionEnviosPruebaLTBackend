using FluentValidation;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;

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
