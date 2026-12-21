USE [GestionEnviosPruebaLT];
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-19
-- Description: Busca la cuenta activa para validar la clave del usuario
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarUsuario @Usuario NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT USU_IdUsuario AS IdUsuario, USU_NombreUsuario AS Usuario, USU_ClaveHash AS ClaveHash
    FROM dbo.Usuarios_ENV WHERE USU_NombreUsuario = @Usuario AND USU_Activo = 1;
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-19
-- Description: Consulta los roles activos del usuario
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paConsultarRolesUsuario @IdUsuario BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ROL_Codigo FROM dbo.UsuariosRoles_ENV
    JOIN dbo.Roles_ENV ON ROL_IdRol = URO_IdRol
    WHERE URO_IdUsuario = @IdUsuario AND URO_Activo = 1 AND ROL_Activo = 1;
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-19
-- Description: Guarda el hash del token de renovacion y la fecha de vencimiento
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paRegistrarSesion
    @IdUsuario BIGINT, @Hash BINARY(32), @Expiracion DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Sesiones_ENV (SES_IdUsuario, SES_HashTokenRenovacion, SES_FechaExpiracion, SES_UsuarioCreacion)
    VALUES (@IdUsuario, @Hash, @Expiracion, @IdUsuario);
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-19
-- Description: Reemplaza el token de renovacion sin extender la vigencia de la sesion
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paRenovarSesion @HashAnterior BINARY(32), @HashNuevo BINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    -- La rotación consume el token anterior sin prolongar la duración máxima de la sesión.
    UPDATE Sesion SET SES_HashTokenRenovacion = @HashNuevo,
        SES_FechaModificacion = SYSUTCDATETIME(), SES_UsuarioModificacion = SES_IdUsuario
    OUTPUT INSERTED.SES_IdUsuario AS IdUsuario, Cuenta.USU_NombreUsuario AS Usuario,
        INSERTED.SES_FechaExpiracion AS Expiracion
    FROM dbo.Sesiones_ENV AS Sesion
    JOIN dbo.Usuarios_ENV AS Cuenta ON USU_IdUsuario = SES_IdUsuario
    WHERE SES_HashTokenRenovacion = @HashAnterior AND SES_Activo = 1
        AND USU_Activo = 1 AND SES_FechaExpiracion > SYSUTCDATETIME();
END;
GO
-- =============================================
-- Author: Juan Camilo Rairan
-- Create date: 2026-12-19
-- Description: Desactiva la sesion para impedir que vuelva a renovarse
-- =============================================
CREATE OR ALTER PROCEDURE dbo.paCerrarSesion @Hash BINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Sesiones_ENV SET SES_Activo = 0, SES_FechaModificacion = SYSUTCDATETIME(),
        SES_UsuarioModificacion = SES_IdUsuario
    WHERE SES_HashTokenRenovacion = @Hash AND SES_Activo = 1;
END;
GO
