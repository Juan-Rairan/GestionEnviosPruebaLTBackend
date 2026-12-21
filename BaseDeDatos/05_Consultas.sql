USE [GestionEnviosPruebaLT];
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-20
-- Description: Recupera los datos originales del envio para reimprimir la guia o la factura
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarEnvio @NumeroRemesa BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ENV_NumeroRemesa AS NumeroRemesa, FAC_NumeroFactura AS NumeroFactura,
        ENV_FechaCreacion AT TIME ZONE 'UTC' AS FechaRegistro, ENV_Peso AS Peso,
        ENV_Largo AS Largo, ENV_Ancho AS Ancho, ENV_Alto AS Alto,
        ENV_Largo * ENV_Ancho * ENV_Alto AS Volumen,
        ENV_ValorDeclarado AS ValorDeclarado, ENV_ValorBruto AS ValorBruto,
        ENV_PorcentajeRecargo / 100.00 AS PorcentajeRecargo, ENV_ValorRecargo AS ValorRecargo,
        ENV_Subtotal AS Subtotal, ENV_PorcentajeIva / 100.00 AS PorcentajeIva, ENV_ValorIva AS ValorIva,
        ENV_TotalPagar AS TotalPagar
    FROM dbo.Envios_ENV JOIN dbo.Facturas_ENV ON FAC_IdEnvio = ENV_IdEnvio
    WHERE ENV_NumeroRemesa = @NumeroRemesa AND ENV_Activo = 1 AND FAC_Activo = 1;

    SELECT PEN_Tipo AS Tipo, PEN_TipoDocumento AS TipoDocumento, PEN_NumeroDocumento AS NumeroDocumento,
        PEN_DigitoVerificacion AS DigitoVerificacion, PEN_PrimerNombre AS PrimerNombre,
        PEN_SegundoNombre AS SegundoNombre, PEN_PrimerApellido AS PrimerApellido,
        PEN_SegundoApellido AS SegundoApellido, PEN_RazonSocial AS RazonSocial, PEN_CodigoCiudad AS CodigoCiudad,
        PEN_NombreCiudad AS Ciudad, PEN_Direccion AS Direccion, PEN_Telefono AS Telefono
    FROM dbo.Envios_ENV JOIN dbo.ParticipantesEnvio_ENV ON ENV_IdEnvio = PEN_IdEnvio
    WHERE ENV_NumeroRemesa = @NumeroRemesa AND ENV_Activo = 1 AND PEN_Activo = 1;
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-20
-- Description: Consulta las ventas por pagina con los filtros del reporte
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarVentas
    @Pagina INT, @TamanoPagina INT, @NumeroRemesa BIGINT = NULL,
    @Desde DATETIME2 = NULL, @HastaExclusivo DATETIME2 = NULL,
    @Origen CHAR(5) = NULL, @Destino CHAR(5) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @Pagina < 1 OR @TamanoPagina NOT BETWEEN 1 AND 100 THROW 51004, 'Paginación inválida.', 1;

    SELECT ENV_IdEnvio AS IdEnvio, ENV_NumeroRemesa AS NumeroRemesa
    INTO #VentasFiltradas
    FROM dbo.Envios_ENV
    JOIN dbo.Facturas_ENV ON FAC_IdEnvio = ENV_IdEnvio AND FAC_Activo = 1
    JOIN dbo.ParticipantesEnvio_ENV AS Origen ON Origen.PEN_IdEnvio = ENV_IdEnvio AND Origen.PEN_Tipo = 'REMITENTE'
    JOIN dbo.ParticipantesEnvio_ENV AS Destino ON Destino.PEN_IdEnvio = ENV_IdEnvio AND Destino.PEN_Tipo = 'DESTINATARIO'
    WHERE ENV_Activo = 1 AND Origen.PEN_Activo = 1 AND Destino.PEN_Activo = 1
        AND (@NumeroRemesa IS NULL OR ENV_NumeroRemesa = @NumeroRemesa)
        AND (@Desde IS NULL OR ENV_FechaCreacion >= @Desde)
        AND (@HastaExclusivo IS NULL OR ENV_FechaCreacion < @HastaExclusivo)
        AND (@Origen IS NULL OR Origen.PEN_CodigoCiudad = @Origen)
        AND (@Destino IS NULL OR Destino.PEN_CodigoCiudad = @Destino)
    OPTION (RECOMPILE);

    SELECT COUNT_BIG(*) FROM #VentasFiltradas;

    SELECT Pagina.NumeroRemesa, FAC_NumeroFactura AS NumeroFactura, ENV_FechaCreacion AT TIME ZONE 'UTC' AS FechaRegistro,
        Origen.PEN_NombreCiudad AS CiudadOrigen, Origen.PEN_Direccion AS DireccionOrigen,
        Destino.PEN_NombreCiudad AS CiudadDestino, Destino.PEN_Direccion AS DireccionDestino,
        ENV_Peso AS Peso, ENV_ValorDeclarado AS ValorDeclarado, ENV_TotalPagar AS TotalPagar
    FROM (SELECT IdEnvio, NumeroRemesa FROM #VentasFiltradas ORDER BY NumeroRemesa DESC
        OFFSET (CONVERT(BIGINT, @Pagina) - 1) * @TamanoPagina ROWS FETCH NEXT @TamanoPagina ROWS ONLY) AS Pagina
    JOIN dbo.Envios_ENV ON ENV_IdEnvio = Pagina.IdEnvio
    JOIN dbo.Facturas_ENV ON FAC_IdEnvio = ENV_IdEnvio
    JOIN dbo.ParticipantesEnvio_ENV AS Origen ON Origen.PEN_IdEnvio = ENV_IdEnvio AND Origen.PEN_Tipo = 'REMITENTE'
    JOIN dbo.ParticipantesEnvio_ENV AS Destino ON Destino.PEN_IdEnvio = ENV_IdEnvio AND Destino.PEN_Tipo = 'DESTINATARIO'
    ORDER BY Pagina.NumeroRemesa DESC;
END;
GO
