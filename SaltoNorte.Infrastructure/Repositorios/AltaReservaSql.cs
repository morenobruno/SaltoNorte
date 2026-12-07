using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SaltoNorte.Application;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.Infrastructure.Repositorios
{
    public class AltaReservaSql : IAltaReserva
    {
        private readonly AppDbContext _contexto;
        private readonly IRepositorioDisponibilidad _disponibilidad;

        public AltaReservaSql(
            AppDbContext contexto,
            IRepositorioDisponibilidad disponibilidad)
        {
            _contexto = contexto;
            _disponibilidad = disponibilidad;
        }

        public Reserva Crear(
            int socioId,
            int espacioId,
            DateTimeOffset inicio,
            DateTimeOffset fin,
            Func<Socio, Espacio, IReadOnlyList<Reserva>, Reserva> preparar)
        {
            try
            {
                using var transaccion = _contexto.Database.BeginTransaction(
                    IsolationLevel.Serializable);

                var socio = _contexto.Socios.Find(socioId)
                    ?? throw new KeyNotFoundException("El socio no existe.");

                var espacio = _contexto.Espacios
                    .Include(e => e.Tipo)
                    .SingleOrDefault(e => e.Id == espacioId)
                    ?? throw new KeyNotFoundException("El espacio no existe.");

                var candidatas = _disponibilidad.ListarReservasRelacionadas(
                    espacio,
                    inicio.ToUniversalTime(),
                    fin.ToUniversalTime());

                var reserva = preparar(socio, espacio, candidatas);

                _contexto.Reservas.Add(reserva);
                _contexto.SaveChanges();
                transaccion.Commit();

                return reserva;
            }
            catch (Exception error)
                when (error.GetBaseException() is SqlException { Number: 1205 })
            {
                throw new InvalidOperationException(
                    "Otra operación coincidió con la reserva. " +
                    "Consultá nuevamente la disponibilidad.",
                    error);
            }
        }
    }
}