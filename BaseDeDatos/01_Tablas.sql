USE [GestionEnviosPruebaLT];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID('dbo.Usuarios_ENV', 'U') IS NULL
CREATE TABLE dbo.Usuarios_ENV (
    USU_IdUsuario BIGINT IDENTITY PRIMARY KEY,
    USU_NombreUsuario NVARCHAR(80) NOT NULL UNIQUE,
    USU_ClaveHash NVARCHAR(512) NOT NULL,
    USU_Activo BIT NOT NULL DEFAULT 1,
    USU_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    USU_UsuarioCreacion BIGINT NULL,
    USU_FechaModificacion DATETIME2 NULL,
    USU_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.Roles_ENV', 'U') IS NULL
CREATE TABLE dbo.Roles_ENV (
    ROL_IdRol INT IDENTITY PRIMARY KEY,
    ROL_Codigo VARCHAR(30) NOT NULL UNIQUE,
    ROL_Activo BIT NOT NULL DEFAULT 1,
    ROL_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ROL_UsuarioCreacion BIGINT NULL,
    ROL_FechaModificacion DATETIME2 NULL,
    ROL_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.UsuariosRoles_ENV', 'U') IS NULL
CREATE TABLE dbo.UsuariosRoles_ENV (
    URO_IdUsuario BIGINT NOT NULL REFERENCES dbo.Usuarios_ENV(USU_IdUsuario),
    URO_IdRol INT NOT NULL REFERENCES dbo.Roles_ENV(ROL_IdRol),
    URO_Activo BIT NOT NULL DEFAULT 1,
    URO_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    URO_UsuarioCreacion BIGINT NULL,
    URO_FechaModificacion DATETIME2 NULL,
    URO_UsuarioModificacion BIGINT NULL,
    PRIMARY KEY (URO_IdUsuario, URO_IdRol)
);

IF OBJECT_ID('dbo.Sesiones_ENV', 'U') IS NULL
CREATE TABLE dbo.Sesiones_ENV (
    SES_IdSesion BIGINT IDENTITY PRIMARY KEY,
    SES_IdUsuario BIGINT NOT NULL REFERENCES dbo.Usuarios_ENV(USU_IdUsuario),
    SES_HashTokenRenovacion BINARY(32) NOT NULL UNIQUE,
    SES_FechaExpiracion DATETIME2 NOT NULL,
    SES_Activo BIT NOT NULL DEFAULT 1,
    SES_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    SES_UsuarioCreacion BIGINT NOT NULL,
    SES_FechaModificacion DATETIME2 NULL,
    SES_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.Ciudades_PAR', 'U') IS NULL
CREATE TABLE dbo.Ciudades_PAR (
    CIU_Codigo CHAR(5) PRIMARY KEY,
    CIU_Nombre NVARCHAR(80) NOT NULL,
    CIU_Activo BIT NOT NULL DEFAULT 1,
    CIU_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CIU_UsuarioCreacion BIGINT NULL,
    CIU_FechaModificacion DATETIME2 NULL,
    CIU_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.TiposDocumento_PAR', 'U') IS NULL
CREATE TABLE dbo.TiposDocumento_PAR (
    TDO_Codigo VARCHAR(12) PRIMARY KEY,
    TDO_Nombre NVARCHAR(80) NOT NULL,
    TDO_Activo BIT NOT NULL DEFAULT 1,
    TDO_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    TDO_UsuarioCreacion BIGINT NULL,
    TDO_FechaModificacion DATETIME2 NULL,
    TDO_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.Parametros_PAR', 'U') IS NULL
CREATE TABLE dbo.Parametros_PAR (
    PAR_IdParametro INT IDENTITY PRIMARY KEY,
    PAR_Codigo VARCHAR(60) NOT NULL UNIQUE,
    PAR_Grupo VARCHAR(30) NOT NULL,
    PAR_Descripcion NVARCHAR(150) NOT NULL,
    PAR_Valor DECIMAL(18,2) NOT NULL CONSTRAINT CK_Parametros_Valor CHECK (PAR_Valor >= 0),
    PAR_Version ROWVERSION,
    PAR_Activo BIT NOT NULL DEFAULT 1,
    PAR_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    PAR_UsuarioCreacion BIGINT NULL,
    PAR_FechaModificacion DATETIME2 NULL,
    PAR_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.Consecutivos_ENV', 'U') IS NULL
CREATE TABLE dbo.Consecutivos_ENV (
    CON_Codigo VARCHAR(20) PRIMARY KEY,
    CON_UltimoNumero BIGINT NOT NULL CHECK (CON_UltimoNumero >= 0),
    CON_Activo BIT NOT NULL DEFAULT 1,
    CON_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CON_UsuarioCreacion BIGINT NULL,
    CON_FechaModificacion DATETIME2 NULL,
    CON_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.Envios_ENV', 'U') IS NULL
CREATE TABLE dbo.Envios_ENV (
    ENV_IdEnvio BIGINT IDENTITY PRIMARY KEY,
    ENV_NumeroRemesa BIGINT NOT NULL UNIQUE,
    ENV_Peso DECIMAL(10,2) NOT NULL CHECK (ENV_Peso > 0),
    ENV_Largo DECIMAL(10,2) NOT NULL CHECK (ENV_Largo > 0),
    ENV_Ancho DECIMAL(10,2) NOT NULL CHECK (ENV_Ancho > 0),
    ENV_Alto DECIMAL(10,2) NOT NULL CHECK (ENV_Alto > 0),
    ENV_Volumen DECIMAL(20,2) NOT NULL CONSTRAINT CK_Envios_Volumen CHECK (ENV_Volumen >= 0),
    ENV_ValorDeclarado DECIMAL(18,2) NOT NULL CHECK (ENV_ValorDeclarado > 0),
    ENV_ValorBruto DECIMAL(22,2) NOT NULL,
    ENV_PorcentajeRecargo DECIMAL(9,2) NOT NULL,
    ENV_ValorRecargo DECIMAL(22,2) NOT NULL,
    ENV_Subtotal DECIMAL(23,2) NOT NULL,
    ENV_PorcentajeIva DECIMAL(9,2) NOT NULL,
    ENV_ValorIva DECIMAL(23,2) NOT NULL,
    ENV_TotalPagar DECIMAL(23,2) NOT NULL,
    ENV_Activo BIT NOT NULL DEFAULT 1,
    ENV_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    ENV_UsuarioCreacion BIGINT NOT NULL REFERENCES dbo.Usuarios_ENV(USU_IdUsuario),
    ENV_FechaModificacion DATETIME2 NULL,
    ENV_UsuarioModificacion BIGINT NULL
);

IF OBJECT_ID('dbo.ParticipantesEnvio_ENV', 'U') IS NULL
CREATE TABLE dbo.ParticipantesEnvio_ENV (
    PEN_IdEnvio BIGINT NOT NULL REFERENCES dbo.Envios_ENV(ENV_IdEnvio),
    PEN_Tipo VARCHAR(15) NOT NULL CHECK (PEN_Tipo IN ('REMITENTE','DESTINATARIO')),
    PEN_TipoDocumento VARCHAR(12) NOT NULL REFERENCES dbo.TiposDocumento_PAR(TDO_Codigo),
    PEN_NumeroDocumento VARCHAR(20) NOT NULL,
    PEN_DigitoVerificacion TINYINT NULL CHECK (PEN_DigitoVerificacion <= 9),
    PEN_PrimerNombre NVARCHAR(100) NULL,
    PEN_SegundoNombre NVARCHAR(100) NULL,
    PEN_PrimerApellido NVARCHAR(100) NULL,
    PEN_SegundoApellido NVARCHAR(100) NULL,
    PEN_RazonSocial NVARCHAR(200) NULL,
    PEN_CodigoCiudad CHAR(5) NOT NULL REFERENCES dbo.Ciudades_PAR(CIU_Codigo),
    PEN_NombreCiudad NVARCHAR(80) NOT NULL,
    PEN_Direccion NVARCHAR(200) NOT NULL,
    PEN_Telefono VARCHAR(10) NOT NULL CHECK (LEN(PEN_Telefono) = 10 AND PEN_Telefono NOT LIKE '%[^0-9]%'),
    PEN_Activo BIT NOT NULL DEFAULT 1,
    PEN_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    PEN_UsuarioCreacion BIGINT NOT NULL REFERENCES dbo.Usuarios_ENV(USU_IdUsuario),
    PEN_FechaModificacion DATETIME2 NULL,
    PEN_UsuarioModificacion BIGINT NULL,
    PRIMARY KEY (PEN_IdEnvio, PEN_Tipo),
    CHECK ((PEN_TipoDocumento = 'NIT' AND PEN_RazonSocial IS NOT NULL AND PEN_DigitoVerificacion IS NOT NULL)
        OR (PEN_TipoDocumento <> 'NIT' AND PEN_PrimerNombre IS NOT NULL AND PEN_PrimerApellido IS NOT NULL))
);

IF OBJECT_ID('dbo.Facturas_ENV', 'U') IS NULL
CREATE TABLE dbo.Facturas_ENV (
    FAC_IdFactura BIGINT IDENTITY PRIMARY KEY,
    FAC_NumeroFactura BIGINT NOT NULL UNIQUE,
    FAC_IdEnvio BIGINT NOT NULL UNIQUE REFERENCES dbo.Envios_ENV(ENV_IdEnvio),
    FAC_Titular VARCHAR(15) NOT NULL DEFAULT 'REMITENTE' CHECK (FAC_Titular = 'REMITENTE'),
    FAC_Activo BIT NOT NULL DEFAULT 1,
    FAC_FechaCreacion DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FAC_UsuarioCreacion BIGINT NOT NULL REFERENCES dbo.Usuarios_ENV(USU_IdUsuario),
    FAC_FechaModificacion DATETIME2 NULL,
    FAC_UsuarioModificacion BIGINT NULL,
    FOREIGN KEY (FAC_IdEnvio, FAC_Titular) REFERENCES dbo.ParticipantesEnvio_ENV(PEN_IdEnvio, PEN_Tipo)
);

COMMIT TRANSACTION;
