using System.ComponentModel.DataAnnotations;

namespace RestauranteManager.Models
{
    public class Reserva
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required]
        public DateTime DataReserva { get; set; }

        [Required]
        public TimeSpan Horario { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Número de pessoas deve ser entre 1 e 20")]
        public int NumeroPessoas { get; set; }

        public int? MesaId { get; set; }

        public string CodigoConfirmacao { get; set; }

        public string Status { get; set; } = "Confirmada";

        public DateTime DataCriacao { get; set; } = DateTime.Now;

        // Relacionamentos
        public virtual Usuario Usuario { get; set; }
        public virtual Mesa Mesa { get; set; }
    }
}