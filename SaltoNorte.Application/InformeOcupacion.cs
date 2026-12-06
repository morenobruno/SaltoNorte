using SaltoNorte.Domain;

namespace SaltoNorte.Application
{
    public abstract class InformeOcupacion : Informe
    {
        private readonly IEnumerable<Espacio> _espacios;
        private readonly IEnumerable<Reserva> _reservas;
        private readonly Func<Espacio, DateTimeOffset, DateTimeOffset, decimal>
            _obtenerHorasDisponibles;

        private readonly List<Reserva> _reservasDelPeriodo = new();
        private readonly List<ResumenOcupacion> _porEspacio = new();
        private readonly List<ResumenOcupacion> _porTipo = new();

        protected IReadOnlyList<ResumenOcupacion> PorEspacio => _porEspacio;
        protected IReadOnlyList<ResumenOcupacion> PorTipo => _porTipo;
        protected decimal RecaudacionTotal { get; private set; }

        protected InformeOcupacion(
            IEnumerable<Espacio> espacios,
            IEnumerable<Reserva> reservas,
            Func<Espacio, DateTimeOffset, DateTimeOffset, decimal> obtenerHorasDisponibles)
        {
            ArgumentNullException.ThrowIfNull(espacios);
            ArgumentNullException.ThrowIfNull(reservas);
            ArgumentNullException.ThrowIfNull(obtenerHorasDisponibles);

            _espacios = espacios;
            _reservas = reservas;
            _obtenerHorasDisponibles = obtenerHorasDisponibles;
        }

        protected override void ReunirDatos()
        {
            _reservasDelPeriodo.Clear();

            foreach (Reserva reserva in _reservas)
            {
                if (reserva.InicioUtc < Hasta && Desde < reserva.FinUtc)
                {
                    _reservasDelPeriodo.Add(reserva);
                }
            }
        }

        protected override void AgruparDatos()
        {
            _porEspacio.Clear();
            _porTipo.Clear();

            foreach (var grupo in _espacios.GroupBy(espacio => espacio.Tipo.Nombre))
            {
                decimal horasReservadasTipo = 0m;
                decimal horasDisponiblesTipo = 0m;
                decimal recaudacionTipo = 0m;

                foreach (Espacio espacio in grupo)
                {
                    ResumenOcupacion fila = ResumirEspacio(espacio);
                    _porEspacio.Add(fila);

                    horasReservadasTipo += fila.HorasReservadas;
                    horasDisponiblesTipo += fila.HorasDisponibles;
                    recaudacionTipo += fila.Recaudacion;
                }

                _porTipo.Add(new ResumenOcupacion(
                    grupo.Key,
                    horasReservadasTipo,
                    horasDisponiblesTipo,
                    recaudacionTipo));
            }
        }

        protected override void CalcularTotales()
        {
            RecaudacionTotal = _porEspacio.Sum(fila => fila.Recaudacion);
        }

        private ResumenOcupacion ResumirEspacio(Espacio espacio)
        {
            decimal horasReservadas = 0m;
            decimal recaudacion = 0m;

            foreach (Reserva reserva in _reservasDelPeriodo)
            {
                bool mismoEspacio = ReferenceEquals(reserva.Espacio, espacio) ||
                    (espacio.Id != 0 && reserva.Espacio.Id == espacio.Id);

                if (!mismoEspacio)
                {
                    continue;
                }

                horasReservadas += HorasReservadasEnPeriodo(reserva);

                if (reserva.InicioUtc >= Desde)
                {
                    recaudacion += reserva.ImporteNeto;
                }
            }

            decimal horasDisponibles = _obtenerHorasDisponibles(espacio, Desde, Hasta);

            if (horasDisponibles < 0m)
            {
                throw new InvalidOperationException(
                    "Las horas disponibles de un espacio no pueden ser negativas.");
            }

            return new ResumenOcupacion(
                espacio.Nombre, horasReservadas, horasDisponibles, recaudacion);
        }

        private decimal HorasReservadasEnPeriodo(Reserva reserva)
        {
            if (reserva.Estado != EstadoReserva.Confirmada &&
                reserva.Estado != EstadoReserva.Finalizada)
            {
                return 0m;
            }

            DateTimeOffset inicio = reserva.InicioUtc > Desde ? reserva.InicioUtc : Desde;
            DateTimeOffset fin = reserva.FinUtc < Hasta ? reserva.FinUtc : Hasta;

            if (fin <= inicio)
            {
                return 0m;
            }

            return (decimal)(fin - inicio).Ticks / TimeSpan.TicksPerHour;
        }
    }
}
