using System.ComponentModel.DataAnnotations;

namespace RestauranteManager.Models
{
    public class Mesa
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Numero { get; set; }

        [Required]
        [Range(1, 20)]
        public int Capacidade { get; set; }

        public bool Ativa { get; set; } = true;

        // Relacionamentos
        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}