using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record ReservaListadoDto(
        int Id,
        string Espacio,
        DateTimeOffset InicioUtc,
        DateTimeOffset FinUtc,
        string Estado,
        decimal ImporteAcordado,
        decimal ImporteReintegrado);

    public class ConsultarReservasDeSocio
    {
        private readonly IRepositorioReservas _repositorio;

        public ConsultarReservasDeSocio(IRepositorioReservas repositorio)
        {
            _repositorio = repositorio;
        }

        public IReadOnlyList<ReservaListadoDto> Ejecutar(
            int socioId, int pagina, int cantidad, DateTimeOffset ahora)
        {
            if (pagina < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pagina), "La página debe ser mayor o igual a 1.");
            }

            if (cantidad < 1 || cantidad > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(cantidad), "La cantidad debe estar entre 1 y 100.");
            }

            var reservas = _repositorio.ListarPorSocio(socioId, pagina, cantidad);
            var resultado = new List<ReservaListadoDto>();

            foreach (var reserva in reservas)
            {
                reserva.ActualizarEstadoTemporal(ahora);

                resultado.Add(new ReservaListadoDto(
                    reserva.Id,
                    reserva.Espacio.Nombre,
                    reserva.InicioUtc,
                    reserva.FinUtc,
                    reserva.Estado.ToString(),
                    reserva.ImporteAcordado,
                    reserva.ImporteReintegrado));
            }

            return resultado;
        }
    }
}
