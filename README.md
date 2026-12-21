# Gestión de envíos · Backend

Esta API en .NET 10 calcula la tarifa, registra la venta y permite consultar remesas, facturas y reportes. **Empieza aquí si vas a probar la aplicación completa.** Cuando la API esté disponible, continúa con la [guía del frontend](https://github.com/Juan-Rairan/GestionEnviosPruebaLTFrontEnd/blob/Desarrollo/README.md).

## 1. Descarga el backend

Necesitas Git y el **SDK de .NET 10**. Si ya tienes el repositorio, abre PowerShell en la carpeta donde está `GestionEnviosPruebaLT.slnx` y pasa al paso 2.

```powershell
git clone --branch Desarrollo https://github.com/Juan-Rairan/GestionEnviosPruebaLTBackend.git
cd .\GestionEnviosPruebaLTBackend
```

## 2. Configura la conexión

**La opción principal es la base de datos publicada.** Copia el `.env` de evaluación en `GestionEnviosPruebaLT.Api/.env`, junto a `Program.cs`. Si el archivo ya está ahí y apunta a la base publicada, pasa al paso 3. No necesitas instalar SQL Server ni ejecutar scripts.

El `.env` se entrega por separado porque contiene la conexión a SQL Server y la clave de firma JWT. Si no lo recibiste, solicítalo al responsable de la prueba o usa la opción local. Para conectarte a la base publicada necesitas acceso al puerto TCP `51433`.

<details>
<summary>Opcional: crear una base local en Windows</summary>

Necesitas SQL Server LocalDB y `sqlcmd`. Desde la raíz del backend, ejecuta:

```powershell
sqllocaldb start MSSQLLocalDB
cd .\BaseDeDatos
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -C -f 65001 -i .\Instalar.sql
cd ..
```

`Instalar.sql` crea `GestionEnviosPruebaLT`, sus tablas y procedimientos. Si prefieres SQL Server Management Studio, ejecuta los scripts `00` a `05` de `BaseDeDatos` en orden. La carpeta `Actualizaciones` solo aplica a instalaciones anteriores.

Si ya tienes un `.env`, guarda una copia privada y cambia únicamente la conexión:

```dotenv
CADENA_CONEXION_SQL='Server=(localdb)\MSSQLLocalDB;Database=GestionEnviosPruebaLT;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
```

Si no tienes `.env`, ejecuta este bloque en la raíz del backend. Genera una clave JWT para tu equipo y crea el archivo sin sobrescribir uno existente.

```powershell
$archivo = '.\GestionEnviosPruebaLT.Api\.env'
if (Test-Path $archivo) {
    Write-Host 'El archivo ya existe. Revisa CADENA_CONEXION_SQL.'
} else {
    $bytes = New-Object byte[] 64
    $generador = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $generador.GetBytes($bytes)
    $generador.Dispose()
    @(
        'NOMBRE_APLICACION=GestionEnviosPruebaLT'
        "CADENA_CONEXION_SQL='Server=(localdb)\MSSQLLocalDB;Database=GestionEnviosPruebaLT;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'"
        "JWT_CLAVE_FIRMA=$([Convert]::ToBase64String($bytes))"
        'JWT_EMISOR=GestionEnviosPruebaLT'
        'JWT_AUDIENCIA=GestionEnviosPruebaLT.Angular'
        'JWT_DURACION_MINUTOS=15'
        'TOKEN_RENOVACION_DURACION_HORAS=8'
        'ORIGEN_FRONTEND=http://localhost:4200'
        'CLAVE_OPERADOR=operador123456'
        'CLAVE_COORDINADOR=coordinador123456'
    ) | Set-Content -Path $archivo -Encoding ascii
}
```

</details>

## 3. Inicia la API

Desde la raíz de `GestionEnviosPruebaLTBackend`:

```powershell
dotnet run --project GestionEnviosPruebaLT.Api --launch-profile http
```

Deja la terminal abierta. Entra a [http://localhost:5100/api/v1/obtenerEstado](http://localhost:5100/api/v1/obtenerEstado). Si ves `Disponible`, ya puedes abrir el frontend o probar la API desde Swagger.

Al iniciar, la API agrega los usuarios, roles, ciudades, tipos de documento, tarifas y consecutivos que falten. Conserva los registros existentes. Por eso cambiar una clave en el `.env` no restablece la de un usuario ya creado.

## 4. Prueba la API desde Swagger

El portal y Swagger tienen flujos de autenticación distintos. Para probar directamente la API desde Swagger usa **Bearer** como se indica abajo. Para probar el portal basta con iniciar sesión desde Angular.

| Usuario de prueba | Clave inicial | Acceso |
| --- | --- | --- |
| `operador` | `operador123456` | Registrar y consultar envíos y documentos. |
| `coordinador` | `coordinador123456` | Lo anterior y el reporte de ventas. |

1. Abre [Swagger](http://localhost:5100/swagger) y selecciona `POST /api/v1/autenticacion/iniciarSesion`.
2. Pulsa **Try it out**, pega el siguiente JSON y pulsa **Execute**.

   ```json
   { "usuario": "coordinador", "clave": "coordinador123456" }
   ```

3. Copia `resultado.tokenAcceso`. En **Authorize**, pega solo el token, sin escribir `Bearer`.
4. Ejecuta `GET /api/v1/obtenerCiudades`. Debes recibir el catálogo de ciudades con código HTTP `200`.

## Sesión del portal

El BFF está integrado en la API. Angular usa `/api/v1/portal/` para iniciar, renovar y cerrar la sesión. El servidor conserva el JWT y el token de renovación. Al navegador le entrega el perfil y una cookie `sesionEnvios` con un identificador aleatorio (`HttpOnly`, `Secure`, `SameSite=Strict`). El esquema JWT de .NET valida internamente el acceso y aplica las mismas políticas de roles que en la API directa.

Abre el portal con el origen exacto de `ORIGEN_FRONTEND` (por defecto `http://localhost:4200`). Las solicitudes del portal requieren `X-Portal` y las escrituras comprueban también el origen. En producción usa HTTPS y publica `/api` bajo el mismo origen del portal.

Esta versión mantiene las sesiones del portal en memoria de una instancia. Recargar el navegador conserva la sesión; reiniciar la API requiere volver a ingresar. Para varias instancias se necesita un almacén compartido y coordinación de la renovación.

## Pruebas unitarias

Desde la raíz del backend, ejecuta las pruebas de Dominio y Aplicación con xUnit y Coverlet. No necesitas iniciar la API ni conectarte a SQL Server.

```powershell
dotnet test GestionEnviosPruebaLT.PruebasUnitarias --collect:"XPlat Code Coverage"
```

La consola muestra la ubicación de `coverage.cobertura.xml` dentro de `TestResults`.

## Cómo está organizado

Usé arquitectura hexagonal para poder probar la liquidación sin depender de SQL Server. **Dominio** contiene las reglas, **Aplicación** coordina los casos de uso y define los puertos, **Infraestructura** implementa la persistencia con Dapper y **Api** expone los controladores HTTP.

Los validadores de FluentValidation están junto a los comandos y consultas de **Aplicación**. El filtro `Api/Filtros/FiltroValidacion.cs` los ejecuta antes de la acción del controlador. Un teléfono con formato incorrecto devuelve `400`; un paquete que supera el volumen máximo permitido por **Dominio** devuelve `422`.

La venta y los consecutivos se guardan en una misma transacción. Si falla el registro, se revierten ambos números. La API también recalcula la tarifa y devuelve `409` si cambió desde la cotización, para que el operador confirme el nuevo valor.
