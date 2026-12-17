using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Convocatoria
    {
        [Key]
        public int Id { get; set; }
        public bool EsTitular { get; set; } // Si es convocado, define si es titular

        public int PartidoId { get; set; }
        public Partido? Partido { get; set; } = null!;

        public int JugadorId { get; set; }
        public Jugador? Jugador { get; set; } = null!;
    }
}
