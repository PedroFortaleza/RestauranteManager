using System.ComponentModel.DataAnnotations;
using RestauranteManager.Enums;

namespace RestauranteManager.Models
{
    public class ItemCardapio
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nome é obrigatório")]
        [StringLength(100)]
        public string Nome { get; set; }

        [StringLength(500)]
        public string Descricao { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero")]
        public decimal PrecoBase { get; set; }

        [Required]
        public Periodo Periodo { get; set; }

        public bool IsSugestaoChefe { get; set; } = false;

        public DateTime? DataSugestao { get; set; }

        // Relacionamentos
        public virtual ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();
        public virtual ICollection<ItemIngrediente> Ingredientes { get; set; } = new List<ItemIngrediente>();
    }
}