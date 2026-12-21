USE [GestionEnviosPruebaLT];
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-19
-- Description: Registra la venta y asigna los consecutivos de remesa y factura en una sola transaccion
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paRegistrarVenta
    @IdUsuario BIGINT, @VersionTarifas BIGINT, @Participantes NVARCHAR(MAX),
    @Peso DECIMAL(10,2), @Largo DECIMAL(10,2), @Ancho DECIMAL(10,2), @Alto DECIMAL(10,2),
    @Volumen DECIMAL(20,6), @ValorDeclarado DECIMAL(18,2), @ValorBruto DECIMAL(22,2),
    @PorcentajeRecargo DECIMAL(9,6), @ValorRecargo DECIMAL(22,2), @Subtotal DECIMAL(23,2),
    @PorcentajeIva DECIMAL(9,6), @ValorIva DECIMAL(23,2), @TotalPagar DECIMAL(23,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @Remesa BIGINT, @Factura BIGINT, @IdEnvio BIGINT, @Fecha DATETIME2 = SYSUTCDATETIME();
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @VersionActual BIGINT;
        SELECT @VersionActual = MAX(CONVERT(BIGINT, PAR_Version)) FROM dbo.Parametros_PAR WITH (HOLDLOCK);
        IF @VersionActual IS NULL OR @VersionActual <> @VersionTarifas
            THROW 51001, 'Las tarifas cambiaron. Confirme nuevamente la cotización.', 1;

        -- Ambos contadores se actualizan en el mismo orden y se revierten junto con la venta.
        UPDATE dbo.Consecutivos_ENV SET @Remesa = CON_UltimoNumero = CON_UltimoNumero + 1,
            CON_UsuarioModificacion = @IdUsuario, CON_FechaModificacion = @Fecha
        WHERE CON_Codigo = 'REMESA' AND CON_Activo = 1;
        UPDATE dbo.Consecutivos_ENV SET @Factura = CON_UltimoNumero = CON_UltimoNumero + 1,
            CON_UsuarioModificacion = @IdUsuario, CON_FechaModificacion = @Fecha
        WHERE CON_Codigo = 'FACTURA' AND CON_Activo = 1;
        IF @Remesa IS NULL OR @Factura IS NULL THROW 51002, 'Faltan consecutivos activos.', 1;

        INSERT dbo.Envios_ENV (ENV_NumeroRemesa, ENV_Peso, ENV_Largo, ENV_Ancho, ENV_Alto,
            ENV_Volumen, ENV_ValorDeclarado, ENV_ValorBruto, ENV_PorcentajeRecargo, ENV_ValorRecargo,
            ENV_Subtotal, ENV_PorcentajeIva, ENV_ValorIva, ENV_TotalPagar, ENV_UsuarioCreacion, ENV_FechaCreacion)
        VALUES (@Remesa, @Peso, @Largo, @Ancho, @Alto, ROUND(@Volumen, 2), @ValorDeclarado, @ValorBruto,
            @PorcentajeRecargo * 100, @ValorRecargo, @Subtotal, @PorcentajeIva * 100, @ValorIva, @TotalPagar, @IdUsuario, @Fecha);
        SET @IdEnvio = SCOPE_IDENTITY();

        INSERT dbo.ParticipantesEnvio_ENV (PEN_IdEnvio, PEN_Tipo, PEN_TipoDocumento, PEN_NumeroDocumento,
            PEN_DigitoVerificacion, PEN_PrimerNombre, PEN_SegundoNombre, PEN_PrimerApellido, PEN_SegundoApellido,
            PEN_RazonSocial, PEN_CodigoCiudad, PEN_NombreCiudad, PEN_Direccion, PEN_Telefono, PEN_UsuarioCreacion)
        SELECT @IdEnvio, Tipo, TipoDocumento, NumeroDocumento, DigitoVerificacion, PrimerNombre, SegundoNombre,
            PrimerApellido, SegundoApellido, RazonSocial, CodigoCiudad, CIU_Nombre, Direccion, Telefono, @IdUsuario
        FROM OPENJSON(@Participantes) WITH (
            Tipo VARCHAR(15), TipoDocumento VARCHAR(12) '$.Documento.Tipo', NumeroDocumento VARCHAR(20) '$.Documento.Numero',
            DigitoVerificacion TINYINT '$.Documento.DigitoVerificacion', PrimerNombre NVARCHAR(100), SegundoNombre NVARCHAR(100),
            PrimerApellido NVARCHAR(100), SegundoApellido NVARCHAR(100), RazonSocial NVARCHAR(200), CodigoCiudad CHAR(5),
            Direccion NVARCHAR(200), Telefono VARCHAR(10)) AS Datos
        JOIN dbo.Ciudades_PAR ON CIU_Codigo = CodigoCiudad AND CIU_Activo = 1
        JOIN dbo.TiposDocumento_PAR ON TDO_Codigo = TipoDocumento AND TDO_Activo = 1;
        IF @@ROWCOUNT <> 2 THROW 51003, 'La ciudad o el tipo de documento no está disponible.', 1;

        INSERT dbo.Facturas_ENV (FAC_NumeroFactura, FAC_IdEnvio, FAC_UsuarioCreacion, FAC_FechaCreacion)
        VALUES (@Factura, @IdEnvio, @IdUsuario, @Fecha);
        COMMIT TRANSACTION;
        SELECT @Remesa AS NumeroRemesa, @Factura AS NumeroFactura;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
