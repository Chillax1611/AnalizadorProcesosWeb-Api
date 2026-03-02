using Microsoft.EntityFrameworkCore;
using AnalizadorProcesos.Api.Models;

namespace AnalizadorProcesos.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Evaluacion> Evaluaciones { get; set; }
        public DbSet<Carrera> Carreras { get; set; }

        // REQUISITO: Agregamos el set de Facultades para habilitar los filtros del Dashboard
        public DbSet<Facultad> Facultades { get; set; }

        public DbSet<RegistroProceso> RegistrosProceso { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuramos la precisión para el promedio del análisis
            modelBuilder.Entity<RegistroProceso>()
                .Property(r => r.ResultadoCalculo)
                .HasPrecision(18, 2);
        }
    }
}