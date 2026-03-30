using System.ComponentModel.DataAnnotations;

namespace RestauranteManager.Models
{
    public class Ingrediente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        public virtual ICollection<ItemIngrediente> ItensCardapio { get; set; } = new List<ItemIngrediente>();
    }
}