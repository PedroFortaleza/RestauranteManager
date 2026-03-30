using RestauranteManager.Enums;

namespace RestauranteManager.DTOs
{
    public class CriarPedidoDTO
    {
        public int UsuarioId { get; set; }
        public TipoAtendimento TipoAtendimento { get; set; }
        public int? EnderecoId { get; set; }
        public List<ItemPedidoDTO> Itens { get; set; }
    }

    public class ItemPedidoDTO
    {
        public int ItemCardapioId { get; set; }
        public int Quantidade { get; set; }
    }

    public class PedidoResponseDTO
    {
        public int Id { get; set; }
        public DateTime DataPedido { get; set; }
        public TipoAtendimento TipoAtendimento { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxaEntrega { get; set; }
        public decimal DescontoTotal { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; }
        public List<ItemPedidoResponseDTO> Itens { get; set; }
        public EnderecoDTO EnderecoEntrega { get; set; }
    }

    public class ItemPedidoResponseDTO
    {
        public string NomeItem { get; set; }
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public bool AplicouDesconto { get; set; }
    }
}