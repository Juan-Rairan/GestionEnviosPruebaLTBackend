using FluentValidation;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Autenticacion.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;
using GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;

namespace GestionEnviosPruebaLT.Api.Extensiones;

public static class CasosDeUso
{
    public static void RegistrarCasosDeUso(this IServiceCollection servicios)
    {
        servicios.AddValidatorsFromAssemblyContaining<IniciarSesionValidador>();
        servicios.AddScoped<IGestionarSesiones, GestorSesiones>();
        servicios.AddScoped<IConsultarAdmision, ConsultarAdmisionManejador>();
        servicios.AddScoped<IRegistrarEnvio, RegistrarEnvioManejador>();
        servicios.AddScoped<IConsultarEnvios, ConsultarEnviosManejador>();
    }
}
