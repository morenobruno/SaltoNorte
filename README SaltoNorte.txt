Salto Norte

API REST para gestionar reservas de un complejo deportivo. Un socio puede consultar espacios y disponibilidad, crear reservas y consultar su historial. La aplicación también gestiona pagos, cancelaciones, promociones y avisos por correo.

Requisitos para ejecutar en Windows

- Visual Studio 2026 con la carga de trabajo de ASP.NET y desarrollo web.
- SDK de .NET 10.
- Una instancia de SQL Server accesible desde la computadora.
- La herramienta `dotnet ef` de la misma versión principal que Entity Framework Core en `SaltoNorte.Infrastructure`.

Abrir `SaltoNorte.slnx` en Visual Studio. Para ejecutar los comandos siguientes, abrir **Ver → Terminal** y ubicarse en la carpeta que contiene la solución.

## 1. Preparar la base de datos

La API lee la cadena de conexión `ConnectionStrings:SaltoNorte`. Revisar su valor en `SaltoNorte.WebApi/appsettings.json` y comprobar que el servidor corresponde a la instancia local.

Para probar la instalación con una base independiente, se puede definir la conexión en Developer PowerShell. Este ejemplo usa LocalDB, autenticación de Windows y una base llamada `SaltoNorteDemo`. Si se utiliza SQL Server Express u otra instancia, cambiar el valor de `Server`.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ConnectionStrings__SaltoNorte = "Server=(localdb)\MSSQLLocalDB;Database=SaltoNorteDemo;Trusted_Connection=True;TrustServerCertificate=True"
```

En esa misma terminal, restaurar las dependencias y aplicar las migraciones:

```powershell
dotnet restore .\SaltoNorte.slnx
dotnet ef database update --project .\SaltoNorte.Infrastructure --startup-project .\SaltoNorte.WebApi
```

2. Cargar los datos de demostración

```powershell
dotnet run --project .\SaltoNorte.WebApi --no-launch-profile -- --cargar-cuentas-demo
```

La carga prepara las cuentas `socio-demo` y `admin-demo`, vincula la cuenta del socio con su registro y crea los espacios y tres reservas de demostración. Al finalizar, la consola informa el identificador del socio vinculado. En una segunda ejecución sobre la base ya preparada, la carga conserva el estado de los espacios demo.

## 3. Iniciar la API y probar una consulta

Si se definió la conexión mediante `$env:ConnectionStrings__SaltoNorte`, iniciar la API desde **la misma terminal** para usar la misma base de datos:

```powershell
dotnet run --project .\SaltoNorte.WebApi
```

Si la conexión ya está configurada en el proyecto, también se puede iniciar desde Visual Studio. Elegir `SaltoNorte.WebApi` como proyecto de inicio, seleccionar el perfil de desarrollo y presionar **F5**.

1. Abrir Swagger en la dirección local que anuncia la aplicación, agregando `/swagger` a la URL.
2. Ejecutar la operación de inicio de sesión con `socio-demo` y la contraseña de demostración correspondiente a la carga local.
3. Copiar el token devuelto y usar el botón **Authorize** de Swagger.
4. Ejecutar la consulta de reservas del socio. Reemplazar `{socioId}` por el identificador que informó la carga:

   ```http
   GET /api/reservas/socio/{socioId}?pagina=1&cantidad=10
   ```

Con el token del socio correspondiente, la respuesta esperada es `200 OK`. En el listado se puede comprobar el espacio reservado, el inicio y fin de la reserva, su estado y los importes.

## 4. Ejecutar las pruebas

```powershell
dotnet test .\SaltoNorte.slnx
```

La solución contiene pruebas de dominio, aplicación e infraestructura. Las pruebas de infraestructura que utilizan SQL Server requieren una instancia local disponible. Entre los casos cubiertos se encuentran la selección de la mejor promoción, los límites de tiempo para confirmar o cancelar y el intento simultáneo de reservar una misma franja.

El informe de la ejecución documentada incluye los casos aprobados, el alcance de la medición y el comando para reproducirla.

[Ver informe de pruebas y cobertura](docs/Informe-de-cobertura.md)