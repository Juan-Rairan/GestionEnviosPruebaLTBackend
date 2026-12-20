using FluentValidation;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;

namespace GestionEnviosPruebaLT.Api.Validadores;

public class IniciarSesionValidador : AbstractValidator<IniciarSesionComando>
{
    public IniciarSesionValidador()
    {
        RuleFor(solicitud => solicitud.Usuario).NotEmpty().MaximumLength(80);
        RuleFor(solicitud => solicitud.Clave).NotEmpty().MaximumLength(256);
    }
}
