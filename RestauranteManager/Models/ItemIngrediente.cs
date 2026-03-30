using System.ComponentModel.DataAnnotations;

namespace RestauranteManager.Models
{
    public class ItemIngrediente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ItemCardapioId { get; set; }

        [Required]
        public int IngredienteId { get; set; }

        // Relacionamentos
        public virtual ItemCardapio ItemCardapio { get; set; }
        public virtual Ingrediente Ingrediente { get; set; }
    }
}