-- Instalacion inicial con SQL Server 2016 SP1 o superior. Ejecutar desde BaseDeDatos:
-- sqlcmd -S localhost -E -b -f 65001 -i Instalar.sql
-- En SSMS sin modo SQLCMD ejecutar 00 a 05 en orden. Actualizaciones es solo para versiones anteriores.
:ON ERROR EXIT
:r .\00_CrearBaseDeDatos.sql
GO
:r .\01_Tablas.sql
GO
:r .\02_Procedimientos.sql
GO
:r .\03_Sesiones.sql
GO
:r .\04_RegistrarVenta.sql
GO
:r .\05_Consultas.sql
GO
-- Al iniciar la API se cargan los usuarios y los datos iniciales que falten.
