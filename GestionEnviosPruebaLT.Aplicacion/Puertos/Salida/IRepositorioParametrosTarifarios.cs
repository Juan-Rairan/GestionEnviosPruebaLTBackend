namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public interface IRepositorioParametrosTarifarios
{
    Task<ConfiguracionTarifaria> ConsultarTarifasVigentesAsync(CancellationToken cancelacion);
}
