using RestauranteManager.Models;
using RestauranteManager.Enums;

namespace RestauranteManager.Repositories
{
    public interface IItemCardapioRepository : IRepository<ItemCardapio>
    {
        Task<IEnumerable<ItemCardapio>> GetItensByPeriodoAsync(Periodo periodo);
        Task<ItemCardapio> GetSugestaoChefeByPeriodoAsync(Periodo periodo, DateTime data);
        Task<IEnumerable<ItemCardapio>> GetItensComIngredientesAsync();
        Task AtualizarSugestoesDiariasAsync();
    }
}