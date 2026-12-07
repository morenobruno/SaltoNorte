using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.Infrastructure.Repositorios
{
    public class RepositorioReservas : IRepositorioReservas
    {
        private readonly AppDbContext _contexto;

        public RepositorioReservas(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public Reserva? ObtenerPorId(int reservaId)
        {
            return _contexto.Reservas
                .AsTracking()
                .Include(reserva => reserva.Socio)
                .Include(reserva => reserva.Espacio)
                    .ThenInclude(espacio => espacio.Tipo)
                .SingleOrDefault(reserva => reserva.Id == reservaId);
        }

        public IReadOnlyList<Reserva> ListarPorSocio(int socioId, int pagina, int cantidad)
        {
            long desde = ((long)pagina - 1) * cantidad;

            if (desde > int.MaxValue)
            {
                return Array.Empty<Reserva>();
            }

            return _contexto.Reservas
                .AsNoTracking()
                .Where(reserva => reserva.Socio.Id == socioId)
                .Include(reserva => reserva.Espacio)
                .OrderByDescending(reserva => reserva.InicioUtc)
                .ThenByDescending(reserva => reserva.Id)
                .Skip((int)desde)
                .Take(cantidad)
                .ToList();
        }

        public void GuardarCambios(Reserva reserva)
        {
            ArgumentNullException.ThrowIfNull(reserva);

            if (_contexto.Entry(reserva).State == EntityState.Detached)
            {
                throw new InvalidOperationException(
                    "La reserva debe obtenerse con este contexto antes de guardarla.");
            }

            _contexto.SaveChanges();
        }
    }
}
