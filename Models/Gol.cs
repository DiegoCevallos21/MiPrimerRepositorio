using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Gol
    {
        [Key]
        public int Id { get; set; }
        [Range(1, 120)]
        public int Minuto { get; set; }

        public int PartidoId { get; set; }
        public Partido? Partido { get; set; } = null!;

        public int JugadorId { get; set; }
        public Jugador? Jugador { get; set; } = null!;
    }
}
