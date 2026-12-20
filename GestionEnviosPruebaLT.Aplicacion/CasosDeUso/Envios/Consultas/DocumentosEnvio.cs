namespace GestionEnviosPruebaLT.Aplicacion.CasosDeUso.Envios.Consultas;

public record ParticipanteRegistrado(
    string Tipo, string TipoDocumento, string NumeroDocumento, byte? DigitoVerificacion,
    string? PrimerNombre, string? SegundoNombre, string? PrimerApellido, string? SegundoApellido,
    string? RazonSocial, string CodigoCiudad, string Ciudad, string Direccion, string Telefono);

public record DetalleVenta(
    long NumeroRemesa, long NumeroFactura, DateTimeOffset FechaRegistro,
    decimal Peso, decimal Largo, decimal Ancho, decimal Alto, decimal Volumen, decimal ValorDeclarado,
    decimal ValorBruto, decimal PorcentajeRecargo, decimal ValorRecargo, decimal Subtotal,
    decimal PorcentajeIva, decimal ValorIva, decimal TotalPagar);

public record EnvioRegistrado(DetalleVenta Venta, ParticipanteRegistrado Remitente, ParticipanteRegistrado Destinatario);

public record Remesa(
    long NumeroRemesa, DateTimeOffset FechaRegistro, ParticipanteRegistrado Remitente,
    ParticipanteRegistrado Destinatario, decimal Peso, decimal Largo, decimal Ancho,
    decimal Alto, decimal Volumen, decimal ValorDeclarado);

public record Factura(
    long NumeroFactura, long NumeroRemesa, DateTimeOffset FechaRegistro, ParticipanteRegistrado Titular,
    decimal ValorBruto, decimal PorcentajeRecargo, decimal ValorRecargo, decimal Subtotal,
    decimal PorcentajeIva, decimal ValorIva, decimal TotalPagar);
