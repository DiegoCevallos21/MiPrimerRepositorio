using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Jugador
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Cedula { get; set; } = string.Empty;
        [Required]
        public string Nombres { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string? Apodo { get; set; } // Opcional
        public int NumeroCamiseta { get; set; }

        public int EquipoId { get; set; }
        public Equipo? Equipo { get; set; }

        public List<Gol> Goles { get; set; } = new(); // Quitamos el '?'
    }
}
