using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Partido
    {
        [Key]
        public int Id { get; set; }

        // DateOnly: la regla se evalúa por día y evita problemas de Kind con Npgsql
        public DateOnly Fecha { get; set; }

        [Required, MaxLength(100)]
        public string Cancha { get; set; } = null!;

        public int EquipoLocalId { get; set; }
        public Equipo? EquipoLocal { get; set; } = null!;

        public int EquipoVisitanteId { get; set; }
        public Equipo? EquipoVisitante { get; set; } = null!;

        // Nullable: el árbitro se asigna después de crear el partido
        public int? ArbitroId { get; set; }
        public Arbitro? Arbitro { get; set; }

        public List<Convocatoria>? Convocatorias { get; set; } = new();
        public List<Gol>? Goles { get; set; } = new();
        public Informe? Informe { get; set; }
    }
}
