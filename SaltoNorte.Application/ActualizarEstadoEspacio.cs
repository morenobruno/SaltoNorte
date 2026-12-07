using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record EstadoEspacioDto(int EspacioId, bool FueraDeServicio);

    public class ActualizarEstadoEspacio
    {
        private readonly IRepositorioEspacios _repositorio;

        public ActualizarEstadoEspacio(IRepositorioEspacios repositorio)
        {
            _repositorio = repositorio;
        }

        public EstadoEspacioDto Ejecutar(int espacioId, bool fueraDeServicio)
        {
            var espacio = _repositorio.ObtenerPorId(espacioId);

            if (espacio is null)
            {
                throw new KeyNotFoundException("No se encontró el espacio.");
            }

            if (fueraDeServicio)
            {
                espacio.PonerFueraDeServicio();
            }
            else
            {
                espacio.Habilitar();
            }

            _repositorio.GuardarCambios();

            return new EstadoEspacioDto(espacio.Id, espacio.FueraDeServicio);
        }
    }
}
