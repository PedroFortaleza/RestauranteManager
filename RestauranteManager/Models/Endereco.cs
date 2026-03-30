using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RestauranteManager.Models
{
    public class Endereco
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "Logradouro é obrigatório")]
        [StringLength(200)]
        public string Logradouro { get; set; }

        [Required(ErrorMessage = "Número é obrigatório")]
        [StringLength(20)]
        public string Numero { get; set; }

        [StringLength(100)]
        public string Complemento { get; set; }

        [Required(ErrorMessage = "Bairro é obrigatório")]
        [StringLength(100)]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "Cidade é obrigatória")]
        [StringLength(100)]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "Estado é obrigatório")]
        [StringLength(2)]
        public string Estado { get; set; }

        [Required(ErrorMessage = "CEP é obrigatório")]
        [StringLength(9)]
        public string CEP { get; set; }

        public bool Principal { get; set; } = false;

        // Relacionamentos
        [JsonIgnore]
        public virtual Usuario Usuario { get; set; }
    }
}