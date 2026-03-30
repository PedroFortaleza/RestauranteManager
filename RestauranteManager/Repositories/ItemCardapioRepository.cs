using Microsoft.EntityFrameworkCore;
using RestauranteManager.Data;
using RestauranteManager.Models;
using RestauranteManager.Enums;

namespace RestauranteManager.Repositories
{
    public class ItemCardapioRepository : Repository<ItemCardapio>, IItemCardapioRepository
    {
        public ItemCardapioRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ItemCardapio>> GetItensByPeriodoAsync(Periodo periodo)
        {
            return await _dbSet
                .Where(i => i.Periodo == periodo)
                .Include(i => i.Ingredientes)
                    .ThenInclude(ii => ii.Ingrediente)
                .ToListAsync();
        }

        public async Task<ItemCardapio> GetSugestaoChefeByPeriodoAsync(Periodo periodo, DateTime data)
        {
            return await _dbSet
                .FirstOrDefaultAsync(i => i.Periodo == periodo &&
                                          i.IsSugestaoChefe &&
                                          i.DataSugestao.HasValue &&
                                          i.DataSugestao.Value.Date == data.Date);
        }

        public async Task<IEnumerable<ItemCardapio>> GetItensComIngredientesAsync()
        {
            return await _dbSet
                .Include(i => i.Ingredientes)
                    .ThenInclude(ii => ii.Ingrediente)
                .ToListAsync();
        }

        public async Task AtualizarSugestoesDiariasAsync()
        {
            var hoje = DateTime.Today;

            // Limpar sugestões antigas
            var sugestoesAntigas = await _dbSet
                .Where(i => i.IsSugestaoChefe && i.DataSugestao != hoje)
                .ToListAsync();

            foreach (var sugestao in sugestoesAntigas)
            {
                sugestao.IsSugestaoChefe = false;
                sugestao.DataSugestao = null;
            }

            // Verificar se já tem sugestão para hoje
            var temSugestaoAlmoco = await _dbSet.AnyAsync(i => i.Periodo == Periodo.Almoco &&
                                                               i.IsSugestaoChefe &&
                                                               i.DataSugestao == hoje);

            var temSugestaoJantar = await _dbSet.AnyAsync(i => i.Periodo == Periodo.Jantar &&
                                                                i.IsSugestaoChefe &&
                                                                i.DataSugestao == hoje);

            if (!temSugestaoAlmoco)
            {
                var novaSugestaoAlmoco = await _dbSet
                    .Where(i => i.Periodo == Periodo.Almoco)
                    .OrderBy(i => Guid.NewGuid())
                    .FirstOrDefaultAsync();

                if (novaSugestaoAlmoco != null)
                {
                    novaSugestaoAlmoco.IsSugestaoChefe = true;
                    novaSugestaoAlmoco.DataSugestao = hoje;
                }
            }

            if (!temSugestaoJantar)
            {
                var novaSugestaoJantar = await _dbSet
                    .Where(i => i.Periodo == Periodo.Jantar)
                    .OrderBy(i => Guid.NewGuid())
                    .FirstOrDefaultAsync();

                if (novaSugestaoJantar != null)
                {
                    novaSugestaoJantar.IsSugestaoChefe = true;
                    novaSugestaoJantar.DataSugestao = hoje;
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}