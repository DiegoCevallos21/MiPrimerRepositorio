using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Arbitro
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public string Categoria { get; set; } = string.Empty;
    }
}
