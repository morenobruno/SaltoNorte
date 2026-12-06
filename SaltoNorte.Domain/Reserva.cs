namespace SaltoNorte.Domain
{
    public class Reserva
    {
        public int Id { get; private set; }
        public Socio Socio { get; private set; }
        public Espacio Espacio { get; private set; }
        public DateTimeOffset CreadaEnUtc { get; private set; }
        public DateTimeOffset InicioUtc { get; private set; }
        public DateTimeOffset FinUtc { get; private set; }
        public EstadoReserva Estado { get; private set; }
        public decimal ImporteAcordado { get; private set; }
        public decimal ImporteCobrado { get; private set; }
        public decimal ImporteReintegrado { get; private set; }
        public decimal ImporteNeto => ImporteCobrado - ImporteReintegrado;


        private Reserva()
        {
            Socio = null!;
            Espacio = null!;
        }

        private Reserva(Socio socio, Espacio espacio, DateTimeOffset inicio,
            DateTimeOffset fin, DateTimeOffset ahora, decimal importe)
        {
            Socio = socio;
            Espacio = espacio;
            CreadaEnUtc = ahora.ToUniversalTime();
            InicioUtc = inicio.ToUniversalTime();
            FinUtc = fin.ToUniversalTime();
            Estado = EstadoReserva.PendienteDePago;
            ImporteAcordado = decimal.Round(importe, 2, MidpointRounding.AwayFromZero);
        }

        public static Reserva Crear(Socio socio, Espacio espacio, DateTimeOffset inicio,
            DateTimeOffset fin, DateTimeOffset ahora, decimal importe)
        {
            ArgumentNullException.ThrowIfNull(socio);
            ArgumentNullException.ThrowIfNull(espacio);

            socio.VerificarQuePuedeReservar();

            if (espacio.FueraDeServicio)
            {
                throw new InvalidOperationException("El espacio está fuera de servicio.");
            }

            if (!EsFranjaValida(inicio, fin, ahora))
            {
                throw new InvalidOperationException(
                    "La reserva debe durar entre una y tres horas " +
                    "y solicitarse con al menos dos horas de anticipación.");
            }

            if (importe < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(importe), "El importe debe ser mayor o igual a cero.");
            }

            return new Reserva(socio, espacio, inicio, fin, ahora, importe);
        }

        internal static bool EsFranjaValida(DateTimeOffset inicio,
            DateTimeOffset fin, DateTimeOffset ahora)
        {
            TimeSpan duracion = fin - inicio;

            return duracion >= TimeSpan.FromHours(1)
                && duracion <= TimeSpan.FromHours(3)
                && inicio - ahora >= TimeSpan.FromHours(2);
        }

        public void ActualizarEstadoTemporal(DateTimeOffset ahora)
        {
            if (Estado == EstadoReserva.PendienteDePago &&
                ahora - CreadaEnUtc >= TimeSpan.FromMinutes(30))
            {
                Estado = EstadoReserva.Vencida;
            }
            else if (Estado == EstadoReserva.Confirmada && ahora >= FinUtc)
            {
                Estado = EstadoReserva.Finalizada;
            }
        }

        public void ConfirmarPago(DateTimeOffset ahora)
        {
            ActualizarEstadoTemporal(ahora);

            if (Estado == EstadoReserva.Vencida)
            {
                throw new InvalidOperationException(
                    "El plazo de pago de la reserva ya venció.");
            }

            if (Estado != EstadoReserva.PendienteDePago)
            {
                throw new InvalidOperationException(
                    "Solo se puede confirmar el pago de una reserva pendiente.");
            }

            ImporteCobrado = ImporteAcordado;
            Estado = EstadoReserva.Confirmada;
        }

        public void Cancelar(DateTimeOffset ahora, decimal porcentajeReintegroTardio)
        {
            ActualizarEstadoTemporal(ahora);

            if (Estado != EstadoReserva.PendienteDePago &&
                Estado != EstadoReserva.Confirmada)
            {
                throw new InvalidOperationException(
                    "Solo se puede cancelar una reserva pendiente de pago o confirmada.");
            }

            if (porcentajeReintegroTardio < 0m || porcentajeReintegroTardio > 100m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(porcentajeReintegroTardio),
                    "El porcentaje de reintegro debe estar entre 0 y 100.");
            }

            decimal reintegro = 0m;

            if (Estado == EstadoReserva.Confirmada)
            {
                reintegro = ImporteAcordado;

                if (InicioUtc - ahora < TimeSpan.FromHours(24))
                {
                    reintegro = decimal.Round(
                        ImporteAcordado * (porcentajeReintegroTardio / 100m),
                        2,
                        MidpointRounding.AwayFromZero);
                }
            }

            ImporteReintegrado = reintegro;
            Estado = EstadoReserva.Cancelada;
        }

        public bool BloqueaFranja(DateTimeOffset inicio, DateTimeOffset fin,
            DateTimeOffset ahora)
        {
            if (fin <= inicio)
            {
                throw new ArgumentException(
                    "El fin de la franja debe ser posterior al inicio.", nameof(fin));
            }

            ActualizarEstadoTemporal(ahora);

            bool estaVigente = Estado == EstadoReserva.PendienteDePago ||
                               Estado == EstadoReserva.Confirmada;

            bool haySuperposicion = InicioUtc < fin && inicio < FinUtc;

            return estaVigente && haySuperposicion;
        }
    }
}
