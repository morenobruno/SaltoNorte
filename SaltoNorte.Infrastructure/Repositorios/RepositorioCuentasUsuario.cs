using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.Infrastructure.Repositorios
{
    public class RepositorioCuentasUsuario : IRepositorioCuentasUsuario
    {
        private readonly AppDbContext _contexto;

        public RepositorioCuentasUsuario(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public CuentaUsuario? ObtenerPorNombreUsuario(string nombreUsuario)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(nombreUsuario);

            string nombre = nombreUsuario.Trim();

            return _contexto.CuentasUsuario
                .AsNoTracking()
                .SingleOrDefault(cuenta => cuenta.NombreUsuario == nombre);
        }
    }
}
