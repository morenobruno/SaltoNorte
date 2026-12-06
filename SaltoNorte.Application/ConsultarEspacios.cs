using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record EspacioListadoDto(
        int Id,
        string Nombre,
        string Tipo,
        int Capacidad,
        bool FueraDeServicio);

    public class ConsultarEspacios
    {
        private readonly IRepositorioEspacios _repositorio;

        public ConsultarEspacios(IRepositorioEspacios repositorio)
        {
            _repositorio = repositorio;
        }

        public IReadOnlyList<EspacioListadoDto> Ejecutar(
            string? nombre, int pagina, int cantidad)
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

            return _repositorio.Listar(nombre, pagina, cantidad)
                .Select(espacio => new EspacioListadoDto(
                    espacio.Id,
                    espacio.Nombre,
                    espacio.Tipo.Nombre,
                    espacio.Capacidad,
                    espacio.FueraDeServicio))
                .ToList();
        }
    }
}
