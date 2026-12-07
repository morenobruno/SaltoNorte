# Salto Norte

Salto Norte es la API que hice para el obligatorio de Diseño y Desarrollo de Aplicaciones. Sirve para llevar las reservas de un complejo deportivo. El socio puede ver qué espacios están libres, reservar una cancha y consultar o cancelar sus reservas. Desde la cuenta de administrador se pueden gestionar los espacios, confirmar pagos, marcar o liberar a un socio como moroso y consultar su historial.

Para la entrega usé la rama `master` y publiqué la API en IIS. En la computadora de la demostración se puede abrir [Healthy](http://127.0.0.1:8085/health) aun con Visual Studio cerrado.

## Preparar el proyecto por primera vez

Trabajé en Windows con Visual Studio 2026, .NET 10 y SQL Server. Para abrir el proyecto, usá `SaltoNorte.slnx` con la carga de trabajo de ASP.NET instalada. Los comandos de esta guía se ejecutan desde la carpeta de la solución en Developer PowerShell. Podés comprobar la versión de la herramienta de Entity Framework con `dotnet ef --version`. El proyecto usa la versión 10.

Para una instalación nueva, este ejemplo crea la configuración de desarrollo con LocalDB y una base llamada `SaltoNorteDemo`. Si usás SQL Server Express u otra instancia, cambiá el servidor en la cadena de conexión. Si ya tenés el proyecto configurado, conservá la clave y las contraseñas que venís usando. Estos valores se guardan en tu perfil de Windows.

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

Con la conexión configurada, ejecutá estos comandos para instalar las dependencias, crear la base y cargar los datos de ejemplo.

```powershell
dotnet restore .\SaltoNorte.slnx
dotnet ef database update --project .\SaltoNorte.Infrastructure --startup-project .\SaltoNorte.WebApi
dotnet run --project .\SaltoNorte.WebApi --no-launch-profile -- --cargar-cuentas-demo
```

La carga prepara dos cuentas, `socio-demo` y `admin-demo`, con las contraseñas que elegiste para cada rol. También deja espacios, tres reservas y socios con distintas condiciones, entre ellos uno premium y otro moroso. Guardá el identificador de socio que aparece al terminar. Te sirve para probar la consulta del administrador. Podés repetir la carga sin duplicar los ejemplos.

## Probar una reserva desde Swagger

```powershell
dotnet run --project .\SaltoNorte.WebApi --launch-profile https
```

Con la API en marcha, abrí [Swagger](https://localhost:7112/swagger). También podés consultar [Healthy en desarrollo](https://localhost:7112/health).

1. En `POST /api/auth/login`, completá `nombreUsuario` con `socio-demo` y `password` con su contraseña. Copiá el `accessToken` de la respuesta y pegalo en **Authorize**.
2. Probá `GET /api/reservas/mias?pagina=1&cantidad=10`. Deberías ver las reservas del socio con un `200 OK`. La API sabe de quién son por el token.
3. Con esa misma sesión, probá `GET /api/reservas/socio/{socioId}?pagina=1&cantidad=10`. Reemplazá `{socioId}` por el identificador que guardaste. Se espera un `403 Forbidden` porque esa consulta es para el administrador.
4. Iniciá sesión como `admin-demo`, cambiá el token en **Authorize** y repetí la consulta. Con un socio existente, la respuesta esperada es `200 OK`.

Si querés probar una cancelación, volvé a usar el token del socio y elegí una reserva propia que se pueda cancelar. `POST /api/reservas/{reservaId}/cancelar` modifica esa reserva y devuelve `204 No Content`. Si repetís la operación con el mismo identificador, se espera un `409 Conflict`. Durante el desarrollo podés ver los avisos de correo en `%TEMP%\SaltoNorte\Correos`.

## Correr las pruebas

```powershell
dotnet test .\SaltoNorte.slnx
```

Las pruebas de infraestructura se conectan a `Server=localhost` con autenticación de Windows, incluso si para probar la API elegiste LocalDB. Esa instancia de SQL Server tiene que estar disponible y tu usuario necesita permisos para crear y eliminar las bases temporales que usan las pruebas.

En el [informe de pruebas y cobertura](docs/Informe-de-cobertura.md) dejé los casos que se ejecutaron y el alcance de la medición.

## Cómo lo publiqué en IIS

Publiqué `SaltoNorte.WebApi` en modo **Release** desde Visual Studio. El sitio se llama `SaltoNorte`, usa `127.0.0.1:8085` y apunta a `C:\inetpub\wwwroot\PublisheSaltoNorte`. Esa dirección se abre desde la misma computadora donde está instalado IIS.

1. Habilitá IIS e instalá el paquete de hospedaje de ASP.NET Core 10. Desde Visual Studio, publicá la WebApi en una carpeta y copiá su contenido a la carpeta del sitio. Ahí deben quedar juntos `web.config` y `SaltoNorte.WebApi.dll`.
2. En la configuración del sitio, asigná a `ConnectionStrings__SaltoNorte` la conexión a la base local y a `Jwt__Clave` una clave generada con 32 bytes aleatorios y codificada en Base64. Guardá esos valores en el equipo de despliegue. Para enviar correos desde ese entorno también hace falta configurar SMTP.
3. Si la base es nueva, aplicá las migraciones y cargá las cuentas de ejemplo apuntando a esa base. En mi instalación usé autenticación de Windows y le di acceso en SQL Server a la cuenta del sitio, `IIS APPPOOL\SaltoNorte`.
4. Abrí [Healthy en IIS](http://127.0.0.1:8085/health). Para probar los dos roles, usá las mismas rutas de login y de consulta de la sección de Swagger, ahora con la base `http://127.0.0.1:8085`. En cada consulta enviá el token del usuario correspondiente en el encabezado `Authorization: Bearer <accessToken>`.

### Qué pasó en la prueba del 7 de diciembre de 2026

Primero abrí `/health` y recibí `200 OK` con el texto `Healthy`. Entré como `socio-demo` y consulté mis reservas. Tanto el login como la consulta respondieron con `200`, y el historial tenía siete reservas.

Al intentar guardar una reserva por primera vez recibí un `500`. Más adelante me pasó lo mismo al cancelarla. En el registro de SQL Server vi que la cuenta de IIS podía leer la tabla de reservas, pero le faltaban permisos para insertar y actualizar. Estos son los permisos que agregué en esa instalación:

```sql
USE [SaltoNorte];
GRANT INSERT, UPDATE ON OBJECT::dbo.Reservas TO [IIS APPPOOL\SaltoNorte];
```

Al repetir el alta, la API respondió con `201 Created`. Se creó la reserva 9 para **Demo defensa - Mitad A**, el 14 de diciembre de 2026 de 15:00 a 16:00, hora de Montevideo. Quedó pendiente de pago, con un importe acordado de 1000. Volví a consultar el historial y ya había ocho reservas.

Intenté reservar otra vez la misma cancha a la misma hora. Recibí un `409 Conflict` y el total siguió en ocho. Después cancelé la reserva 9 con la cuenta del socio. La respuesta fue `204 No Content` y, al consultar de nuevo, la reserva seguía en el historial con el estado **Cancelada**.

Por último, con ese mismo token probé `GET /api/reservas/socio/1`. La respuesta fue `403 Forbidden`, tal como se esperaba para una cuenta de socio.


## Documentos de la entrega

- [Informe de decisiones y diagramas](<docs/SaltoNorte Informe-Desiciones de diseno.pdf>)
- [Revisión OWASP](<docs/Checklist-OWASP.md>)
- [Autoevaluación](<docs/Autoevaluacion individual.md>)
- [Registro de uso de IA](<IA.md>)
