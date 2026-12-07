using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;

namespace SaltoNorte.Infrastructure.Repositorios
{
    public class RepositorioSocios : IRepositorioSocios
    {
        private readonly AppDbContext _contexto;

        public RepositorioSocios(AppDbContext contexto)
        {
            _contexto = contexto;
        }

        public Socio? ObtenerPorId(int socioId)
        {
            return _contexto.Socios.Find(socioId);
        }

        public void GuardarCambios()
        {
            _contexto.SaveChanges();
        }
    }
}
