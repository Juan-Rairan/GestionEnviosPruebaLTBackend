namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Reportes.Consultas;

public class ConsultarVentasConsulta
{
    public int Pagina { get; init; } = 1;
    public int TamanoPagina { get; init; } = 20;
    public long? NumeroRemesa { get; init; }
    public DateOnly? Desde { get; init; }
    public DateOnly? Hasta { get; init; }
    public string? Origen { get; init; }
    public string? Destino { get; init; }
}

public record ResumenVenta(long NumeroRemesa, long NumeroFactura, DateTimeOffset FechaRegistro,
    string CiudadOrigen, string DireccionOrigen, string CiudadDestino, string DireccionDestino,
    decimal Peso, decimal ValorDeclarado, decimal TotalPagar);

public record ReporteVentas(int Pagina, int TamanoPagina, long TotalRegistros, IReadOnlyList<ResumenVenta> Ventas);
