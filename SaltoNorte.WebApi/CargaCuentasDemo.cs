using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.WebApi
{
    public static class CargaCuentasDemo
    {
        private const string CorreoSocioDemo = "prueba.swagger@example.com";
        private const string NombreCanchaCompleta = "Demo defensa - Cancha completa";

        public static async Task EjecutarAsync(IServiceProvider servicios)
        {
            using var scope = servicios.CreateScope();
            var proveedor = scope.ServiceProvider;

            var contexto = proveedor.GetRequiredService<AppDbContext>();
            var configuracion = proveedor.GetRequiredService<IConfiguration>();
            var hasher = proveedor.GetRequiredService<IPasswordHasher<CuentaUsuario>>();
            var servicioReservas = proveedor.GetRequiredService<ServicioDeReservas>();
            var reloj = proveedor.GetRequiredService<TimeProvider>();

            await using var transaccion = await contexto.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var socioDemo = await ObtenerOCrearSocioAsync(
                contexto,
                CorreoSocioDemo,
                "Socio de prueba Swagger",
                CategoriaSocio.Regular);

            await ObtenerOCrearSocioAsync(
                contexto,
                "premium.defensa@example.com",
                "Ana Premium",
                CategoriaSocio.Premium);

            await ObtenerOCrearSocioAsync(
                contexto,
                "moroso.defensa@example.com",
                "Bruno Moroso",
                CategoriaSocio.Regular,
                morosoAlCrear: true);

            // La cuenta de socio necesita el Id que asigna SQL Server.
            await contexto.SaveChangesAsync();

            await CargarCuentasAsync(contexto, socioDemo, configuracion, hasher);

            bool ejemplosCreados = await CargarEjemplosAsync(
                contexto, socioDemo, servicioReservas, reloj.GetUtcNow());

            await contexto.SaveChangesAsync();
            await transaccion.CommitAsync();

            Console.WriteLine($"Carga completada. socio-demo está vinculado al socio {socioDemo.Id}.");
            Console.WriteLine(ejemplosCreados
                ? "Se crearon los espacios y las tres reservas de demostración."
                : "Los espacios de demostración ya estaban cargados. Se conservó su estado actual.");
        }

        private static async Task<Socio> ObtenerOCrearSocioAsync(
            AppDbContext contexto,
            string correo,
            string nombre,
            CategoriaSocio categoria,
            bool morosoAlCrear = false)
        {
            var existente = await contexto.Socios
                .SingleOrDefaultAsync(s => s.Correo == correo);

            if (existente is not null)
            {
                return existente;
            }

            var socio = new Socio(nombre, correo, categoria);

            if (morosoAlCrear)
            {
                socio.MarcarMoroso();
            }

            contexto.Socios.Add(socio);
            return socio;
        }

        private static async Task CargarCuentasAsync(
            AppDbContext contexto,
            Socio socio,
            IConfiguration configuracion,
            IPasswordHasher<CuentaUsuario> hasher)
        {
            var cuentaSocio = await contexto.CuentasUsuario
                .SingleOrDefaultAsync(c => c.NombreUsuario == "socio-demo");

            if (cuentaSocio is null)
            {
                string hash = CrearHash("Demo:PasswordSocio", configuracion, hasher);
                contexto.CuentasUsuario.Add(
                    CuentaUsuario.CrearParaSocio("socio-demo", hash, socio.Id));
            }
            else if (cuentaSocio.Rol != RolUsuario.Socio ||
                     cuentaSocio.SocioId != socio.Id)
            {
                throw new InvalidOperationException(
                    "La cuenta socio-demo ya existe con otro rol o pertenece a otro socio.");
            }

            var cuentaAdmin = await contexto.CuentasUsuario
                .SingleOrDefaultAsync(c => c.NombreUsuario == "admin-demo");

            if (cuentaAdmin is null)
            {
                string hash = CrearHash("Demo:PasswordAdmin", configuracion, hasher);
                contexto.CuentasUsuario.Add(
                    CuentaUsuario.CrearParaAdministrador("admin-demo", hash));
            }
            else if (cuentaAdmin.Rol != RolUsuario.Administrador ||
                     cuentaAdmin.SocioId is not null)
            {
                throw new InvalidOperationException(
                    "La cuenta admin-demo ya existe con un rol o vínculo inesperado.");
            }
        }

        private static async Task<bool> CargarEjemplosAsync(
            AppDbContext contexto,
            Socio socio,
            ServicioDeReservas servicioReservas,
            DateTimeOffset ahora)
        {
            // Los cuatro espacios y las tres reservas se crean juntos.
            // Al repetir la carga, se conservan los cambios hechos durante la demo.
            bool yaCargados = await contexto.Espacios
                .AnyAsync(e => e.Nombre == NombreCanchaCompleta);

            if (yaCargados)
            {
                return false;
            }

            var tipoCompleta = await ObtenerOCrearTipoAsync(
                contexto, "Demo defensa - Fútbol 11", 2000m);

            var tipoMitad = await ObtenerOCrearTipoAsync(
                contexto, "Demo defensa - Fútbol 7", 1000m);

            var tipoPadel = await ObtenerOCrearTipoAsync(
                contexto, "Demo defensa - Pádel", 800m);

            var completa = new Espacio(NombreCanchaCompleta, 22, tipoCompleta);
            var mitadA = new Espacio("Demo defensa - Mitad A", 14, tipoMitad, completa);
            var mitadB = new Espacio("Demo defensa - Mitad B", 14, tipoMitad, completa);
            var padel = new Espacio("Demo defensa - Pádel en mantenimiento", 4, tipoPadel);

            padel.PonerFueraDeServicio();
            contexto.Espacios.AddRange(completa, mitadA, mitadB, padel);

            // En Montevideo, 18:00 UTC corresponde a las 15:00 locales
            // para las fechas actuales de la demostración.
            var primerInicio = new DateTimeOffset(
                ahora.UtcDateTime.Date.AddDays(2).AddHours(18),
                TimeSpan.Zero);

            var ejemplos = new List<Reserva>();

            var pendiente = servicioReservas.Reservar(
                socio, mitadA, primerInicio, primerInicio.AddHours(1),
                ejemplos, ahora);

            ejemplos.Add(pendiente);

            // Esta reserva permite demostrar que reservar una mitad bloquea
            // la cancha completa y deja disponible la otra mitad.
            var inicioConfirmada = primerInicio.AddDays(1);
            var confirmada = servicioReservas.Reservar(
                socio, mitadB, inicioConfirmada, inicioConfirmada.AddHours(1),
                ejemplos, ahora);

            confirmada.ConfirmarPago(ahora);
            ejemplos.Add(confirmada);

            var inicioCancelada = primerInicio.AddDays(2);
            var cancelada = servicioReservas.Reservar(
                socio, completa, inicioCancelada, inicioCancelada.AddHours(1),
                ejemplos, ahora);

            // Se cancela estando pendiente: no hubo pago ni reintegro.
            cancelada.Cancelar(ahora, 0m);
            ejemplos.Add(cancelada);

            contexto.Reservas.AddRange(ejemplos);
            return true;
        }

        private static async Task<TipoEspacio> ObtenerOCrearTipoAsync(
            AppDbContext contexto,
            string nombre,
            decimal tarifaPorHora)
        {
            var existente = await contexto.TiposEspacio.FindAsync(nombre);

            if (existente is not null)
            {
                return existente;
            }

            var tipo = new TipoEspacio(nombre, tarifaPorHora);
            contexto.TiposEspacio.Add(tipo);
            return tipo;
        }

        private static string CrearHash(
            string clave,
            IConfiguration configuracion,
            IPasswordHasher<CuentaUsuario> hasher)
        {
            string? password = configuracion[clave];

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException($"Falta configurar {clave}.");
            }

            return hasher.HashPassword(null!, password);
        }
    }
}