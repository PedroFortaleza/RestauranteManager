using System.ComponentModel.DataAnnotations;
using RestauranteManager.Enums;

namespace RestauranteManager.Models
{
    public class Pedido
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [Required]
        public DateTime DataPedido { get; set; } = DateTime.Now;

        [Required]
        public TipoAtendimento TipoAtendimento { get; set; }

        public decimal Subtotal { get; set; }

        public decimal TaxaEntrega { get; set; }

        public decimal DescontoTotal { get; set; }

        public decimal ValorTotal { get; set; }

        public string Status { get; set; } = "Pendente";

        public int? EnderecoEntregaId { get; set; }

        // Relacionamentos
        public virtual Usuario Usuario { get; set; }
        public virtual Endereco EnderecoEntrega { get; set; }
        public virtual ICollection<ItemPedido> ItensPedido { get; set; } = new List<ItemPedido>();
    }
}