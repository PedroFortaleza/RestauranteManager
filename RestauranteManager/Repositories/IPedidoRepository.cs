using RestauranteManager.Models;
using RestauranteManager.Enums;

namespace RestauranteManager.Repositories
{
    public interface IPedidoRepository : IRepository<Pedido>
    {
        Task<IEnumerable<Pedido>> GetPedidosByUsuarioAsync(int usuarioId);
        Task<Pedido> GetPedidoCompletoAsync(int pedidoId);
        Task<IEnumerable<Pedido>> GetPedidosByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<decimal> GetFaturamentoPorTipoAsync(DateTime inicio, DateTime fim, TipoAtendimento tipo);
        Task<IEnumerable<Pedido>> GetPedidosPorTipoAsync(DateTime inicio, DateTime fim, TipoAtendimento tipo);
    }
}
