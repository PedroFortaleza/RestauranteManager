using RestauranteManager.DTOs;
using RestauranteManager.Enums;

namespace RestauranteManager.Services
{
    public interface IPedidoService
    {
        Task<PedidoResponseDTO> CriarPedidoAsync(CriarPedidoDTO pedidoDTO);
        Task<PedidoResponseDTO> GetPedidoByIdAsync(int pedidoId);
        Task<IEnumerable<PedidoResponseDTO>> GetPedidosByUsuarioAsync(int usuarioId);
        Task<RelatorioFaturamentoDTO> GetFaturamentoPorPeriodoAsync(DateTime inicio, DateTime fim);
        Task<IEnumerable<ItemMaisVendidoDTO>> GetItensMaisVendidosAsync(DateTime inicio, DateTime fim);
        Task<decimal> CalcularTaxaEntregaAsync(TipoAtendimento tipo, decimal subtotal, int hora);
    }
}