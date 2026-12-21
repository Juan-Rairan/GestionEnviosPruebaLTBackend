using FluentValidation;

namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;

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
