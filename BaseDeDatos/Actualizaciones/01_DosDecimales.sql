USE [GestionEnviosPruebaLT];
GO
-- Solo para bases anteriores. Actualizar también los procedimientos de los scripts 02, 04 y 05.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @Restriccion SYSNAME, @Sentencia NVARCHAR(500);

IF COLUMNPROPERTY(OBJECT_ID('dbo.Parametros_PAR'), 'PAR_Valor', 'Scale') = 6
BEGIN
    UPDATE dbo.Parametros_PAR
    SET PAR_Valor = PAR_Valor * 100,
        PAR_Descripcion = REPLACE(PAR_Descripcion, N'Fracción del', N'Porcentaje del')
    WHERE PAR_Codigo = 'TASA_IVA' OR PAR_Codigo LIKE 'RANGO[_]%[_]PORCENTAJE';

    IF EXISTS (SELECT 1 FROM dbo.Parametros_PAR WHERE PAR_Valor <> ROUND(PAR_Valor, 2))
        THROW 51005, 'Hay parámetros que perderían precisión. Revise sus valores antes de migrar.', 1;

    SELECT @Restriccion = name FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.Parametros_PAR')
        AND COL_NAME(parent_object_id, parent_column_id) = 'PAR_Valor' AND is_system_named = 1;
    SET @Sentencia = N'ALTER TABLE dbo.Parametros_PAR DROP CONSTRAINT ' + QUOTENAME(@Restriccion);
    EXEC sys.sp_executesql @Sentencia;
    ALTER TABLE dbo.Parametros_PAR ALTER COLUMN PAR_Valor DECIMAL(18,2) NOT NULL;
    ALTER TABLE dbo.Parametros_PAR ADD CONSTRAINT CK_Parametros_Valor CHECK (PAR_Valor >= 0);
END;

IF COLUMNPROPERTY(OBJECT_ID('dbo.Envios_ENV'), 'ENV_PorcentajeRecargo', 'Scale') = 6
BEGIN
    UPDATE dbo.Envios_ENV
    SET ENV_PorcentajeRecargo = ENV_PorcentajeRecargo * 100,
        ENV_PorcentajeIva = ENV_PorcentajeIva * 100;

    IF EXISTS (SELECT 1 FROM dbo.Envios_ENV WHERE ENV_PorcentajeRecargo <> ROUND(ENV_PorcentajeRecargo, 2)
        OR ENV_PorcentajeIva <> ROUND(ENV_PorcentajeIva, 2))
        THROW 51006, 'Hay porcentajes históricos que perderían precisión.', 1;

    ALTER TABLE dbo.Envios_ENV ALTER COLUMN ENV_PorcentajeRecargo DECIMAL(9,2) NOT NULL;
    ALTER TABLE dbo.Envios_ENV ALTER COLUMN ENV_PorcentajeIva DECIMAL(9,2) NOT NULL;
END;

IF COLUMNPROPERTY(OBJECT_ID('dbo.Envios_ENV'), 'ENV_Volumen', 'Scale') = 6
BEGIN
    SET @Restriccion = NULL;
    SELECT @Restriccion = name FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.Envios_ENV')
        AND COL_NAME(parent_object_id, parent_column_id) = 'ENV_Volumen' AND is_system_named = 1;
    SET @Sentencia = N'ALTER TABLE dbo.Envios_ENV DROP CONSTRAINT ' + QUOTENAME(@Restriccion);
    EXEC sys.sp_executesql @Sentencia;
    ALTER TABLE dbo.Envios_ENV ALTER COLUMN ENV_Volumen DECIMAL(20,2) NOT NULL;
    ALTER TABLE dbo.Envios_ENV ADD CONSTRAINT CK_Envios_Volumen CHECK (ENV_Volumen >= 0);
END;

COMMIT TRANSACTION;
