using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.WebApi
{
    public static class CargaCuentasDemo
    {
        public static async Task EjecutarAsync(IServiceProvider servicios)
        {
            using var scope = servicios.CreateScope();

            var contexto = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<CuentaUsuario>>();
            var configuracion = scope.ServiceProvider
                .GetRequiredService<IConfiguration>();

            const string correoSocio = "prueba.swagger@example.com";

            var socio = await contexto.Socios
                .SingleOrDefaultAsync(s => s.Correo == correoSocio);

            if (socio is null)
            {
                throw new InvalidOperationException(
                    $"Falta el socio de prueba con correo {correoSocio}.");
            }

            var cuentaSocio = await contexto.CuentasUsuario
                .SingleOrDefaultAsync(c => c.NombreUsuario == "socio-demo");

            var cuentaAdmin = await contexto.CuentasUsuario
                .SingleOrDefaultAsync(c => c.NombreUsuario == "admin-demo");

            if (cuentaSocio is not null &&
                (cuentaSocio.Rol != RolUsuario.Socio || cuentaSocio.SocioId != socio.Id))
            {
                throw new InvalidOperationException(
                    "El nombre socio-demo ya pertenece a otra cuenta.");
            }

            if (cuentaAdmin is not null &&
                (cuentaAdmin.Rol != RolUsuario.Administrador || cuentaAdmin.SocioId is not null))
            {
                throw new InvalidOperationException(
                    "El nombre admin-demo ya pertenece a otra cuenta.");
            }

            if (cuentaSocio is null)
            {
                string hash = CrearHash("Demo:PasswordSocio", configuracion, hasher);
                contexto.CuentasUsuario.Add(
                    CuentaUsuario.CrearParaSocio("socio-demo", hash, socio.Id));
            }

            if (cuentaAdmin is null)
            {
                string hash = CrearHash("Demo:PasswordAdmin", configuracion, hasher);
                contexto.CuentasUsuario.Add(
                    CuentaUsuario.CrearParaAdministrador("admin-demo", hash));
            }

            int creadas = await contexto.SaveChangesAsync();
            Console.WriteLine($"Cuentas de prueba creadas: {creadas}.");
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

            // El PasswordHasher estándar calcula el hash a partir de la contraseña.
            // La entidad se construye después, con el hash ya generado.
            return hasher.HashPassword(null!, password);
        }
    }
}
