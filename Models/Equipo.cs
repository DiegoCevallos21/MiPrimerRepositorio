using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    // 1. Equipo
    public class Equipo
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Facultad { get; set; } = string.Empty;

        public List<Jugador>? Jugadores { get; set; } = new();
    }
}
