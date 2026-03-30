using Microsoft.EntityFrameworkCore;
using RestauranteManager.Data;
using RestauranteManager.Models;
using RestauranteManager.Enums;

namespace RestauranteManager.Repositories
{
    public class PedidoRepository : Repository<Pedido>, IPedidoRepository
    {
        public PedidoRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Pedido>> GetPedidosByUsuarioAsync(int usuarioId)
        {
            return await _dbSet
                .Where(p => p.UsuarioId == usuarioId)
                .Include(p => p.ItensPedido)
                    .ThenInclude(ip => ip.ItemCardapio)
                .Include(p => p.EnderecoEntrega)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();
        }

        public async Task<Pedido> GetPedidoCompletoAsync(int pedidoId)
        {
            return await _dbSet
                .Include(p => p.Usuario)
                .Include(p => p.ItensPedido)
                    .ThenInclude(ip => ip.ItemCardapio)
                .Include(p => p.EnderecoEntrega)
                .FirstOrDefaultAsync(p => p.Id == pedidoId);
        }

        public async Task<IEnumerable<Pedido>> GetPedidosByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _dbSet
                .Where(p => p.DataPedido >= inicio && p.DataPedido <= fim)
                .Include(p => p.ItensPedido)
                    .ThenInclude(ip => ip.ItemCardapio)
                .ToListAsync();
        }

        public async Task<decimal> GetFaturamentoPorTipoAsync(DateTime inicio, DateTime fim, TipoAtendimento tipo)
        {
            return await _dbSet
                .Where(p => p.DataPedido >= inicio && p.DataPedido <= fim && p.TipoAtendimento == tipo)
                .SumAsync(p => p.ValorTotal);
        }

        public async Task<IEnumerable<Pedido>> GetPedidosPorTipoAsync(DateTime inicio, DateTime fim, TipoAtendimento tipo)
        {
            return await _dbSet
                .Where(p => p.DataPedido >= inicio && p.DataPedido <= fim && p.TipoAtendimento == tipo)
                .Include(p => p.ItensPedido)
                .ToListAsync();
        }
    }
}