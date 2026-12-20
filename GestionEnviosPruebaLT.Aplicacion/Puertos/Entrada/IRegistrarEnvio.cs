using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Entrada;

public interface IRegistrarEnvio
{
    Task<VentaRegistrada> RegistrarEnvioAsync(RegistrarEnvioComando comando, long idUsuario, CancellationToken cancelacion);
}
