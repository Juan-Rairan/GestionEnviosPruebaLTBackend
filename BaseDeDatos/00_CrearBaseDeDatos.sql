USE [master];
GO
IF DB_ID(N'GestionEnviosPruebaLT') IS NULL
BEGIN
    IF SERVERPROPERTY('IsLocalDB') = 1
    BEGIN
        -- Las instancias LocalDB del usuario comparten la carpeta predeterminada de datos.
        DECLARE @Carpeta NVARCHAR(4000);
        SELECT @Carpeta = LEFT(physical_name, LEN(physical_name) - CHARINDEX(N'\', REVERSE(physical_name)) + 1)
        FROM sys.master_files WHERE database_id = DB_ID(N'master') AND file_id = 1;

        IF @Carpeta IS NULL THROW 51008, 'No se pudo localizar la carpeta de la instancia LocalDB.', 1;
        SET @Carpeta = REPLACE(@Carpeta, N'''', N'''''');
        DECLARE @CrearBase NVARCHAR(MAX) = N'CREATE DATABASE [GestionEnviosPruebaLT]
            ON PRIMARY (NAME = N''GestionEnviosPruebaLT'', FILENAME = N''' + @Carpeta + N'GestionEnviosPruebaLT.mdf'')
            LOG ON (NAME = N''GestionEnviosPruebaLT_log'', FILENAME = N''' + @Carpeta + N'GestionEnviosPruebaLT_log.ldf'')';
        EXEC sys.sp_executesql @CrearBase;
    END
    ELSE
        EXEC(N'CREATE DATABASE [GestionEnviosPruebaLT]');
END;
GO
USE [GestionEnviosPruebaLT];
GO
IF (SELECT compatibility_level FROM sys.databases WHERE database_id = DB_ID()) < 130
    THROW 51007, 'Se requiere nivel de compatibilidad 130 o superior para OPENJSON.', 1;
GO
