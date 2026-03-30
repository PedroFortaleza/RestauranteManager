using System.ComponentModel.DataAnnotations;

namespace RestauranteManager.Models
{
    public class ItemPedido
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PedidoId { get; set; }

        [Required]
        public int ItemCardapioId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }

        public decimal PrecoUnitario { get; set; }

        public decimal Subtotal { get; set; }

        public bool AplicouDescontoSugestao { get; set; } = false;

        // Relacionamentos
        public virtual Pedido Pedido { get; set; }
        public virtual ItemCardapio ItemCardapio { get; set; }
    }
}