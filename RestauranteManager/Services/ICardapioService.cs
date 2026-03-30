using RestauranteManager.DTOs;
using RestauranteManager.Enums;

namespace RestauranteManager.Services
{
    public interface ICardapioService
    {
        Task<IEnumerable<ItemCardapioDTO>> GetItensByPeriodoAsync(Periodo periodo);
        Task<SugestaoChefeDTO> GetSugestaoChefeAsync();
        Task<ItemCardapioDTO> GetItemByIdAsync(int id);
        Task AtualizarSugestoesDiariasAsync();
    }
}