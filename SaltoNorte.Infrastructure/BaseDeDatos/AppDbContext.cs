using Microsoft.EntityFrameworkCore;
using SaltoNorte.Domain;

namespace SaltoNorte.Infrastructure.BaseDeDatos
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Socio> Socios => Set<Socio>();
        public DbSet<TipoEspacio> TiposEspacio => Set<TipoEspacio>();
        public DbSet<Espacio> Espacios => Set<Espacio>();
        public DbSet<Reserva> Reservas => Set<Reserva>();
        public DbSet<CuentaUsuario> CuentasUsuario => Set<CuentaUsuario>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var cuenta = modelBuilder.Entity<CuentaUsuario>();

            cuenta.Property(c => c.NombreUsuario)
                .HasMaxLength(100)
                .IsRequired();

            cuenta.HasIndex(c => c.NombreUsuario)
                .IsUnique();

            cuenta.Property(c => c.PasswordHash)
                .IsRequired();

            cuenta.HasOne<Socio>()
                .WithMany()
                .HasForeignKey(c => c.SocioId)
                .OnDelete(DeleteBehavior.Restrict);

            var tipoEspacio = modelBuilder.Entity<TipoEspacio>();

            tipoEspacio.HasKey(tipo => tipo.Nombre);

            tipoEspacio.Property(tipo => tipo.TarifaPorHora)
                .HasPrecision(18, 2);

            var espacio = modelBuilder.Entity<Espacio>();

            espacio.HasOne(e => e.Tipo)
                .WithMany()
                .HasForeignKey("TipoEspacioNombre")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            espacio.HasOne(e => e.Padre)
                .WithMany(e => e.Partes)
                .HasForeignKey("PadreId")
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            espacio.Navigation(e => e.Partes)
                .HasField("_partes")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            var reserva = modelBuilder.Entity<Reserva>();

            reserva.HasOne(r => r.Socio)
                .WithMany()
                .HasForeignKey("SocioId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            reserva.HasOne(r => r.Espacio)
                .WithMany()
                .HasForeignKey("EspacioId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            reserva.Property(r => r.ImporteAcordado).HasPrecision(18, 2);
            reserva.Property(r => r.ImporteCobrado).HasPrecision(18, 2);
            reserva.Property(r => r.ImporteReintegrado).HasPrecision(18, 2);

            reserva.Ignore(r => r.ImporteNeto);
        }
    }
}
