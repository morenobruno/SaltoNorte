using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.Infrastructure.Repositorios
{
    public class RepositorioEspacios : IRepositorioEspacios
    {
        private readonly AppDbContext _contexto;

        public RepositorioEspacios(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public Espacio? ObtenerPorId(int espacioId)
        {
            return _contexto.Espacios.Find(espacioId);
        }

        public TipoEspacio? ObtenerTipoPorNombre(string nombre)
        {
            return _contexto.TiposEspacio.Find(nombre);
        }

        public void Agregar(Espacio espacio)
        {
            _contexto.Espacios.Add(espacio);
        }

        public void GuardarCambios()
        {
            _contexto.SaveChanges();
        }

        public IReadOnlyList<Espacio> Listar(string? nombre, int pagina, int cantidad)
        {
            var consulta = _contexto.Espacios
                .AsNoTracking()
                .Include(espacio => espacio.Tipo)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                string filtro = nombre.Trim();
                consulta = consulta.Where(espacio => espacio.Nombre.Contains(filtro));
            }

            long desde = ((long)pagina - 1) * cantidad;

            if (desde > int.MaxValue)
            {
                return Array.Empty<Espacio>();
            }

            return consulta
                .OrderBy(espacio => espacio.Nombre)
                .ThenBy(espacio => espacio.Id)
                .Skip((int)desde)
                .Take(cantidad)
                .ToList();
        }
    }
}