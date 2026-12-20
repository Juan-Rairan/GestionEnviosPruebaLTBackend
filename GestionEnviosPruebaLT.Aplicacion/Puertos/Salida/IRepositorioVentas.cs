using GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Comandos;
using GestionEnviosPruebaLT.Dominio.Entidades;

namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public interface IRepositorioVentas
{
    Task<NumerosVenta> RegistrarVentaAsync(Envio envio, long idUsuario, long versionTarifas, CancellationToken cancelacion);
}
