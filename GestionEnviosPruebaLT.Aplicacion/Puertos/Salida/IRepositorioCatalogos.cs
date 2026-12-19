namespace GestionEnviosPruebaLT.Aplicacion.Puertos.Salida;

public record ElementoCatalogo(string Codigo, string Nombre);

public interface IRepositorioCatalogos
{
    Task<IReadOnlyList<ElementoCatalogo>> ConsultarCiudadesAsync(CancellationToken cancelacion);
    Task<IReadOnlyList<ElementoCatalogo>> ConsultarTiposDocumentoAsync(CancellationToken cancelacion);
}
