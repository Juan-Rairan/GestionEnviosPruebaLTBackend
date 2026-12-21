USE [GestionEnviosPruebaLT];
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-18
-- Description: Agrega los datos iniciales que faltan sin modificar los existentes
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paCargarDatosIniciales
    @HashOperador NVARCHAR(512),
    @HashCoordinador NVARCHAR(512)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        -- Dos instancias de la API pueden iniciar al mismo tiempo.
        DECLARE @ResultadoBloqueo INT;
        EXEC @ResultadoBloqueo = sys.sp_getapplock @Resource = 'CargaInicialEnvios',
            @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 15000;
        IF @ResultadoBloqueo < 0 THROW 51000, 'No se pudo iniciar la carga inicial.', 1;

        INSERT dbo.Roles_ENV (ROL_Codigo)
        SELECT Codigo FROM (VALUES ('Operador'), ('Coordinador')) AS Roles(Codigo)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Roles_ENV WHERE ROL_Codigo = Roles.Codigo);

        DECLARE @Cuentas TABLE (Nombre NVARCHAR(80), ClaveHash NVARCHAR(512), Rol VARCHAR(30));
        INSERT @Cuentas VALUES (N'operador', @HashOperador, 'Operador'), (N'coordinador', @HashCoordinador, 'Coordinador');

        INSERT dbo.Usuarios_ENV (USU_NombreUsuario, USU_ClaveHash)
        SELECT Nombre, ClaveHash FROM @Cuentas
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Usuarios_ENV WHERE USU_NombreUsuario = Nombre);

        INSERT dbo.UsuariosRoles_ENV (URO_IdUsuario, URO_IdRol)
        SELECT USU_IdUsuario, ROL_IdRol FROM @Cuentas
        JOIN dbo.Usuarios_ENV ON USU_NombreUsuario = Nombre
        JOIN dbo.Roles_ENV ON ROL_Codigo = Rol
        WHERE NOT EXISTS (SELECT 1 FROM dbo.UsuariosRoles_ENV WHERE URO_IdUsuario = USU_IdUsuario AND URO_IdRol = ROL_IdRol);

        INSERT dbo.Consecutivos_ENV (CON_Codigo, CON_UltimoNumero)
        SELECT Codigo, 1000000 FROM (VALUES ('REMESA'), ('FACTURA')) AS Contadores(Codigo)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Consecutivos_ENV WHERE CON_Codigo = Contadores.Codigo);

        INSERT dbo.TiposDocumento_PAR (TDO_Codigo, TDO_Nombre)
        SELECT Codigo, Nombre FROM (VALUES ('CC', N'Cédula de ciudadanía'), ('CE', N'Cédula de extranjería'),
            ('NIT', N'Número de identificación tributaria'), ('PASAPORTE', N'Pasaporte')) AS Documentos(Codigo, Nombre)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.TiposDocumento_PAR WHERE TDO_Codigo = Documentos.Codigo);

        INSERT dbo.Ciudades_PAR (CIU_Codigo, CIU_Nombre)
        SELECT Codigo, Nombre FROM (VALUES
            ('05001', N'Medellín'), ('08001', N'Barranquilla'), ('11001', N'Bogotá D.C.'),
            ('13001', N'Cartagena de Indias'), ('15001', N'Tunja'), ('17001', N'Manizales'),
            ('18001', N'Florencia'), ('19001', N'Popayán'), ('20001', N'Valledupar'),
            ('23001', N'Montería'), ('27001', N'Quibdó'), ('41001', N'Neiva'),
            ('44001', N'Riohacha'), ('47001', N'Santa Marta'), ('50001', N'Villavicencio'),
            ('52001', N'Pasto'), ('54001', N'Cúcuta'), ('63001', N'Armenia'),
            ('66001', N'Pereira'), ('68001', N'Bucaramanga'), ('70001', N'Sincelejo'),
            ('73001', N'Ibagué'), ('76001', N'Cali'), ('81001', N'Arauca'),
            ('85001', N'Yopal'), ('86001', N'Mocoa'), ('88001', N'San Andrés'),
            ('91001', N'Leticia'), ('94001', N'Inírida'), ('95001', N'San José del Guaviare'),
            ('97001', N'Mitú'), ('99001', N'Puerto Carreño')) AS Ciudades(Codigo, Nombre)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Ciudades_PAR WHERE CIU_Codigo = Ciudades.Codigo);

        INSERT dbo.Parametros_PAR (PAR_Codigo, PAR_Grupo, PAR_Valor, PAR_Descripcion)
        SELECT Codigo, Grupo, Valor, Descripcion FROM (VALUES
            ('TARIFA_BASE', 'TARIFA', 45000, N'Tarifa inicial en COP'),
            ('PESO_BASE', 'TARIFA', 5, N'Kilogramos incluidos en la tarifa inicial'),
            ('VALOR_KILOGRAMO_ADICIONAL', 'TARIFA', 2000, N'Precio en COP por kilogramo adicional'),
            ('VOLUMEN_MAXIMO', 'LIMITES', 1.2, N'Volumen máximo en metros cúbicos'),
            ('VALOR_DECLARADO_MAXIMO', 'LIMITES', 1500000, N'Tope del último rango en COP'),
            ('TASA_IVA', 'IMPUESTOS', 19.00, N'Porcentaje de IVA sobre el subtotal'),
            ('RANGO_01_HASTA', 'RECARGOS', 100000, N'Límite superior del primer rango'),
            ('RANGO_01_PORCENTAJE', 'RECARGOS', 1.00, N'Porcentaje del bruto en el primer rango'),
            ('RANGO_02_HASTA', 'RECARGOS', 500000, N'Límite superior del segundo rango'),
            ('RANGO_02_PORCENTAJE', 'RECARGOS', 1.50, N'Porcentaje del bruto en el segundo rango'),
            ('RANGO_03_HASTA', 'RECARGOS', 750000, N'Límite superior del tercer rango'),
            ('RANGO_03_PORCENTAJE', 'RECARGOS', 2.50, N'Porcentaje del bruto en el tercer rango'),
            ('RANGO_04_HASTA', 'RECARGOS', 1000000, N'Límite superior del cuarto rango'),
            ('RANGO_04_PORCENTAJE', 'RECARGOS', 3.00, N'Porcentaje del bruto en el cuarto rango'),
            ('RANGO_05_PORCENTAJE', 'RECARGOS', 4.00, N'Porcentaje del bruto en el último rango')
        ) AS Parametros(Codigo, Grupo, Valor, Descripcion)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Parametros_PAR WHERE PAR_Codigo = Parametros.Codigo);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-18
-- Description: Consulta las tarifas vigentes y su version para liquidar el envio
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarParametros
AS
BEGIN
    SET NOCOUNT ON;
    -- El dominio trabaja con fracciones; en la tabla se editan porcentajes.
    SELECT PAR_Codigo AS Codigo,
        CASE WHEN PAR_Codigo = 'TASA_IVA' OR PAR_Codigo LIKE 'RANGO[_]%[_]PORCENTAJE'
            THEN PAR_Valor / 100.00 ELSE PAR_Valor END AS Valor,
        (SELECT MAX(CONVERT(BIGINT, PAR_Version)) FROM dbo.Parametros_PAR WITH (HOLDLOCK)) AS Version
    FROM dbo.Parametros_PAR WITH (HOLDLOCK)
    WHERE PAR_Activo = 1;
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-18
-- Description: Lista las ciudades disponibles para el origen y el destino
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarCiudades
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CIU_Codigo AS Codigo, CIU_Nombre AS Nombre
    FROM dbo.Ciudades_PAR WHERE CIU_Activo = 1 ORDER BY CIU_Nombre;
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-18
-- Description: Lista los tipos de documento permitidos para registrar un envio
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarTiposDocumento
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TDO_Codigo AS Codigo, TDO_Nombre AS Nombre
    FROM dbo.TiposDocumento_PAR WHERE TDO_Activo = 1 ORDER BY TDO_Nombre;
END;
GO
