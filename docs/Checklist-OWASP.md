# Salto Norte · Revisión de seguridad de la API

## Entrar como socio y consultar reservas

La primera prueba en IIS fue iniciar sesión con el socio de prueba. Pude entrar y consultar mis reservas. Para el login revisé también el código de `AuthController`: si las credenciales son incorrectas, devuelve `401`. En `Program.cs` se comprueban la firma del token, quién lo emitió, para qué aplicación sirve y hasta cuándo es válido. Me quedó pendiente probar en IIS qué pasa con un token vencido (API2).

Para listar mis reservas, la API toma mi identidad del token. Al cancelar, también comprueba que la reserva me pertenezca. En las pruebas automatizadas hay un caso en el que un socio intenta cancelar una reserva ajena. La reserva queda como estaba y tampoco se envía el evento de cancelación (API1).

En IIS probé además una consulta reservada al administrador. Usé el mismo token de socio y la API respondió `403`. Confirmar el pago de una reserva también requiere el rol de administrador (API5).

## Pedir una cancha y repetir la reserva

Al crear una reserva, el socio elige la cancha y las horas de inicio y fin. Esos son los datos que recibe `SolicitudCrearReserva`. El importe lo calcula la aplicación y el estado inicial también se define al crearla (API3).

Después intenté reservar otra vez la misma cancha en el mismo horario. Recibí un `409` y la cantidad de reservas siguió siendo la misma. Queda otra situación por revisar: qué pasaría si un socio pidiera muchas franjas *distintas* en pocos minutos. La prueba de la reserva duplicada solo cubre el cruce de horarios (API6).

En el listado de espacios sí hay un límite concreto. Se pueden pedir entre 1 y 100 resultados por página. En la configuración de la aplicación no encontré un límite de solicitudes por cliente. Tampoco hice una prueba de carga para ver cómo responde el sitio cuando recibe muchos pedidos al mismo tiempo (API4).

## Lo que quedó publicado en IIS

Las pruebas se hicieron en mi equipo, por HTTP, en `127.0.0.1:8085`. La aplicación tiene configurada la redirección a HTTPS y habilita Swagger en desarrollo. Quedó pendiente comprobar el certificado y la conexión HTTPS en IIS (API8).

Al revisar los controladores encontré `WeatherForecastController`, que todavía declara la consulta del clima que viene con la plantilla. Queda por decidir si esa ruta tiene que formar parte de la entrega y comparar las rutas publicadas con las que figuran en la documentación (API9).

## Avisos y servicios externos

En el login y en el alta de reservas, el usuario envía sus credenciales o los datos del turno. En esas dos operaciones no encontré ningún campo donde pueda escribir una dirección para que el servidor la visite (API7).

En la cancelación, las pruebas llegan hasta el guardado de la reserva y la publicación del evento de aviso. Si más adelante se conecta un proveedor externo, quedará por probar qué pasa cuando devuelve una respuesta inesperada. En esta entrega no se verificó una llamada HTTP real a ese proveedor (API10).

La evidencia de las pruebas está en [el informe de cobertura](Informe-de-cobertura.md) y en el apartado de IIS del informe de decisiones. Los códigos entre paréntesis corresponden a [OWASP API Security Top 10, edición 2023](https://owasp.org/API-Security/editions/2023/en/0x11-t10/).
