# Salto Norte

API REST para gestionar los espacios y las reservas de un complejo deportivo. Un socio puede consultar la disponibilidad, reservar y cancelar sus propias reservas. Un administrador puede gestionar espacios y morosidad, confirmar pagos y consultar las reservas de cualquier socio.

## Preparar el entorno local

Se necesita Windows, el SDK de .NET 10, SQL Server y la herramienta de Entity Framework Core 10 (`dotnet ef --version`). Para trabajar desde Visual Studio 2026, abrir `SaltoNorte.slnx` con la carga de trabajo de ASP.NET instalada. Ejecutar los comandos desde la carpeta de la solución en Developer PowerShell.

Para configurar **una instalación nueva**, el siguiente ejemplo usa LocalDB y una base llamada `SaltoNorteDemo`. Para SQL Server Express o una instancia propia, ajustar el servidor de la conexión. Los secretos de desarrollo quedan en el perfil local del usuario. Si la instalación ya tiene una clave JWT y cuentas demo, conservar sus valores.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$api = '.\SaltoNorte.WebApi'
dotnet user-secrets set 'ConnectionStrings:SaltoNorte' 'Server=(localdb)\MSSQLLocalDB;Database=SaltoNorteDemo;Trusted_Connection=True;TrustServerCertificate=True' --project $api

$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
dotnet user-secrets set 'Jwt:Clave' ([Convert]::ToBase64String($bytes)) --project $api

foreach ($rol in 'Socio', 'Admin') {
    $entrada = Read-Host "Elegí la contraseña demo para $rol" -AsSecureString
    $credencial = [System.Net.NetworkCredential]::new('', $entrada)
    dotnet user-secrets set "Demo:Password$rol" $credencial.Password --project $api
}
```

## Crear la base y cargar los ejemplos

```powershell
dotnet restore .\SaltoNorte.slnx
dotnet ef database update --project .\SaltoNorte.Infrastructure --startup-project .\SaltoNorte.WebApi
dotnet run --project .\SaltoNorte.WebApi --no-launch-profile -- --cargar-cuentas-demo
```

La carga crea las cuentas `socio-demo` y `admin-demo`, socios de ejemplo (entre ellos uno premium y otro moroso), espacios y tres reservas para la demostración. Anotar el identificador de socio que aparece al final. Al repetir la carga se conservan los ejemplos ya creados. Las contraseñas configuradas se usan al crear las cuentas.

## Ejecutar y probar en Swagger

```powershell
dotnet run --project .\SaltoNorte.WebApi --launch-profile https
```

El perfil HTTPS del proyecto usa `https://localhost:7112`. Con la aplicación en ejecución, abrir `/health` para comprobar que responde y `/swagger` para probarla en desarrollo.

1. Ejecutar `POST /api/auth/login` con `nombreUsuario` y `password`. Para probar como socio, usar `socio-demo` y la contraseña elegida para ese rol.
2. Copiar el valor de `accessToken` y pegarlo en **Authorize** en Swagger.
3. Ejecutar `GET /api/reservas/mias?pagina=1&cantidad=10`. La API identifica al socio por el token y devuelve sus reservas con `200 OK`.
4. Con ese mismo token, consultar `GET /api/reservas/socio/{socioId}?pagina=1&cantidad=10`, sustituyendo el identificador por el de la carga. La respuesta esperada para el rol socio es `403 Forbidden`.
5. Iniciar sesión como `admin-demo`, reemplazar el token en Swagger y repetir la consulta por identificador. Para el socio de demostración se espera `200 OK`.

Para demostrar la cancelación, usar la sesión del socio y una reserva propia que todavía pueda cancelarse. Ejecutar `POST /api/reservas/{reservaId}/cancelar`. La primera cancelación válida devuelve `204 No Content`; al repetirla sobre la misma reserva se espera `409 Conflict`. Esta operación cambia los datos de prueba. En desarrollo, los mensajes de correo se escriben en `%TEMP%\SaltoNorte\Correos`.

## Pruebas automatizadas

```powershell
dotnet test .\SaltoNorte.slnx
```

Las pruebas de infraestructura que usan SQL Server tienen su propia conexión a `Server=localhost` con autenticación de Windows. Requieren que esa instancia esté disponible y que el usuario pueda crear y eliminar las bases temporales de prueba, incluso si la API se ejecuta con LocalDB.

[Informe de pruebas y cobertura](docs/Informe-de-cobertura.md)

## Publicación local en IIS

La API se publicó en configuración Release desde Visual Studio. El sitio SaltoNorte usa HTTP en `127.0.0.1:8085` y apunta a `C:\inetpub\wwwroot\PublisheSaltoNorte`. Esta dirección funciona desde la PC donde está instalado IIS.

1. Habilitar IIS e instalar el paquete de hospedaje de ASP.NET Core 10. Publicar el proyecto `SaltoNorte.WebApi` en una carpeta y copiar su contenido a la ruta física del sitio. En esa carpeta quedan juntos `web.config` y `SaltoNorte.WebApi.dll`.
2. Configurar para el sitio `ConnectionStrings__SaltoNorte` con la conexión a la base SaltoNorte de la instancia local de SQL Server, y `Jwt__Clave` con una clave de firma de 32 bytes aleatorios codificada en Base64. Conservar la clave en la máquina del despliegue. Para enviar avisos por correo en este entorno también se necesita la configuración SMTP.
3. Preparar las migraciones y las cuentas demo si se usa una base nueva. Con autenticación de Windows, SQL Server debe reconocer a `IIS APPPOOL\SaltoNorte` y darle los permisos necesarios para cada operación.
4. Para probar el sitio, abrir `http://127.0.0.1:8085/health`, iniciar sesión con `POST /api/auth/login` y usar el token obtenido como Bearer en `GET /api/reservas/mias`.

### Prueba del 7 de diciembre de 2026

| Operación desde IIS | Resultado observado |
|---|---|
| Consultar la salud de la API | HTTP 200, respuesta `Healthy` |
| Iniciar sesión como `socio-demo` | HTTP 200, token emitido |
| Consultar las reservas propias con ese token | HTTP 200, siete reservas |
| Crear una reserva en una franja disponible | HTTP 201. Reserva 9 para Demo defensa - Mitad A, el 14/12/2026 de 15:00 a 16:00 (Montevideo), pendiente de pago. |
| Consultar las reservas después del alta | HTTP 200. El socio pasó de siete a ocho reservas. La lista incluyó la reserva 9 con importe acordado de 1000. |
| Repetir el alta para la misma cancha y horario | HTTP 409 Conflict. El total siguió en ocho y había una sola reserva en esa franja. |
| Cancelar la reserva 9 como su titular | HTTP 204 No Content. Al volver a consultar el historial, la reserva 9 figuraba como Cancelada entre las ocho reservas. |
| Consultar `GET /api/reservas/socio/1` con el token del socio | HTTP 403 Forbidden. La consulta por identificador está reservada al administrador. |

La primera alta y el primer intento de cancelación devolvieron HTTP 500. El registro de SQL Server permitió identificar los permisos que faltaban a la cuenta del sitio. Con el acceso de lectura ya configurado, se concedieron estos permisos sobre la tabla de reservas y se repitieron las operaciones:

```sql
USE [SaltoNorte];
GRANT INSERT, UPDATE ON OBJECT::dbo.Reservas TO [IIS APPPOOL\SaltoNorte];
```
