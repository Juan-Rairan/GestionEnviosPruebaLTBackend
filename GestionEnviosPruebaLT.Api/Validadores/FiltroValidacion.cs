using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestionEnviosPruebaLT.Api.Validadores;

public class FiltroValidacion : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext contexto, ActionExecutionDelegate continuar)
    {
        List<ValidationFailure> errores = [];
        HttpContext contextoHttp = contexto.HttpContext;

        foreach (object? argumento in contexto.ActionArguments.Values)
        {
            if (argumento is null or CancellationToken)
            {
                continue;
            }

            Type tipoValidador = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            IEnumerable<IValidator> validadores = contextoHttp.RequestServices.GetServices(tipoValidador).OfType<IValidator>();
            foreach (IValidator validador in validadores)
            {
                ValidationContext<object> validacion = new ValidationContext<object>(argumento);
                ValidationResult resultado = await validador.ValidateAsync(validacion, contextoHttp.RequestAborted);
                errores.AddRange(resultado.Errors);
            }
        }

        if (errores.Count > 0)
        {
            throw new ValidationException(errores);
        }

        await continuar();
    }
}
