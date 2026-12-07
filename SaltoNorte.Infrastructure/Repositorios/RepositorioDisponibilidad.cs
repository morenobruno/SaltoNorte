using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.Infrastructure.Repositorios
{
    public class RepositorioDisponibilidad : IRepositorioDisponibilidad
    {
        private readonly AppDbContext _contexto;

        public RepositorioDisponibilidad(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public IReadOnlyList<Reserva> ListarReservasRelacionadas(
            Espacio espacio,
            DateTimeOffset desdeUtc,
            DateTimeOffset hastaUtc)
        {
            var espacios = _contexto.Espacios
                .AsTracking()
                .ToList();

            var idsRelacionados = espacios
                .Where(candidato => espacio.ComparteEspacioCon(candidato))
                .Select(candidato => candidato.Id)
                .ToArray();

            return _contexto.Reservas
                .AsTracking()
                .Include(reserva => reserva.Espacio)
                .Where(reserva =>
                    idsRelacionados.Contains(reserva.Espacio.Id) &&
                    reserva.InicioUtc < hastaUtc &&
                    reserva.FinUtc > desdeUtc &&
                    (reserva.Estado == EstadoReserva.PendienteDePago ||
                     reserva.Estado == EstadoReserva.Confirmada))
                .OrderBy(reserva => reserva.InicioUtc)
                .ToList();
        }
    }
}