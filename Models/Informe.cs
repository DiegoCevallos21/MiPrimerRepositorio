using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Informe
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Observaciones { get; set; } = null!;
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        public int PartidoId { get; set; }
        public Partido? Partido { get; set; } = null!;
    }
}
