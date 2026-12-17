using WebApplication1.Models;

using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Data
{
    public class LigaUTNContext : DbContext
    {
        public LigaUTNContext(DbContextOptions<LigaUTNContext> options) : base(options) { }

        public DbSet<Equipo> Equipos => Set<Equipo>();
        public DbSet<Jugador> Jugadores => Set<Jugador>();
        public DbSet<Arbitro> Arbitros => Set<Arbitro>();
        public DbSet<Partido> Partidos => Set<Partido>();
        public DbSet<Convocatoria> Convocatorias => Set<Convocatoria>();
        public DbSet<Gol> Goles => Set<Gol>();
        public DbSet<Informe> Informes => Set<Informe>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // --- Reglas de Unicidad ---
            // Cada equipo tiene un nombre que no se repite
            modelBuilder.Entity<Equipo>().HasIndex(e => e.Nombre).IsUnique();

            // No puede haber jugadores con la misma cédula
            modelBuilder.Entity<Jugador>().HasIndex(j => j.Cedula).IsUnique();

            // Dentro de un mismo equipo no pueden repetirse los números de camiseta
            modelBuilder.Entity<Jugador>()
                .HasIndex(j => new { j.EquipoId, j.NumeroCamiseta }).IsUnique();

            // Un jugador no puede ser convocado dos veces al mismo partido
            modelBuilder.Entity<Convocatoria>()
                .HasIndex(c => new { c.PartidoId, c.JugadorId }).IsUnique();

            // --- Relaciones 1 a 1 ---
            // Un partido tiene un único informe
            modelBuilder.Entity<Informe>()
                .HasOne(i => i.Partido)
                .WithOne(p => p.Informe)
                .HasForeignKey<Informe>(i => i.PartidoId);

            // --- Relaciones de Partido (para evitar errores de borrado en cascada) ---
            modelBuilder.Entity<Partido>()
                .HasOne(p => p.EquipoLocal)
                .WithMany()
                .HasForeignKey(p => p.EquipoLocalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.EquipoVisitante)
                .WithMany()
                .HasForeignKey(p => p.EquipoVisitanteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Partido>()
                .HasOne(p => p.Arbitro)
                .WithMany()
                .HasForeignKey(p => p.ArbitroId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
