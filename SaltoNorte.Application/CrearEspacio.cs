using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;

namespace SaltoNorte.Application
{
    public record SolicitudAltaEspacio(
        string Nombre,
        int Capacidad,
        string Tipo,
        int? PadreId);

    public class CrearEspacio
    {
        private readonly IRepositorioEspacios _repositorio;

        public CrearEspacio(IRepositorioEspacios repositorio)
        {
            _repositorio = repositorio;
        }

        public EspacioListadoDto Ejecutar(SolicitudAltaEspacio solicitud)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(solicitud.Nombre);
            ArgumentException.ThrowIfNullOrWhiteSpace(solicitud.Tipo);

            if (solicitud.PadreId is <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(solicitud.PadreId),
                    "El identificador del espacio padre debe ser positivo.");
            }

            var tipo = _repositorio.ObtenerTipoPorNombre(solicitud.Tipo.Trim())
                ?? throw new KeyNotFoundException("El tipo de espacio no existe.");

            Espacio? padre = null;

            if (solicitud.PadreId is int padreId)
            {
                padre = _repositorio.ObtenerPorId(padreId)
                    ?? throw new KeyNotFoundException("El espacio padre no existe.");
            }

            var espacio = new Espacio(
                solicitud.Nombre.Trim(),
                solicitud.Capacidad,
                tipo,
                padre);

            _repositorio.Agregar(espacio);
            _repositorio.GuardarCambios();

            return new EspacioListadoDto(
                espacio.Id,
                espacio.Nombre,
                tipo.Nombre,
                espacio.Capacidad,
                espacio.FueraDeServicio);
        }
    }
}
