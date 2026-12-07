using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record MorosidadSocioDto(int SocioId, bool Moroso);

    public class ActualizarMorosidadSocio
    {
        private readonly IRepositorioSocios _repositorio;

        public ActualizarMorosidadSocio(IRepositorioSocios repositorio)
        {
            _repositorio = repositorio;
        }

        public MorosidadSocioDto Ejecutar(int socioId, bool moroso)
        {
            var socio = _repositorio.ObtenerPorId(socioId);

            if (socio is null)
            {
                throw new KeyNotFoundException("No se encontró el socio.");
            }

            if (moroso)
            {
                socio.MarcarMoroso();
            }
            else
            {
                socio.Regularizar();
            }

            _repositorio.GuardarCambios();

            return new MorosidadSocioDto(socio.Id, socio.Moroso);
        }
    }
}
