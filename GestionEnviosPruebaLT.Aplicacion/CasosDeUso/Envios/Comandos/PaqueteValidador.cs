using FluentValidation;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;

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
