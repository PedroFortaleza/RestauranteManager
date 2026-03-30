using RestauranteManager.DTOs;
using RestauranteManager.Models;
using RestauranteManager.Repositories;
using RestauranteManager.Enums;

namespace RestauranteManager.Services
{
    public class CardapioService : ICardapioService
    {
        private readonly IItemCardapioRepository _itemCardapioRepository;

        public CardapioService(IItemCardapioRepository itemCardapioRepository)
        {
            _itemCardapioRepository = itemCardapioRepository;
        }

        public async Task<IEnumerable<ItemCardapioDTO>> GetItensByPeriodoAsync(Periodo periodo)
        {
            var itens = await _itemCardapioRepository.GetItensByPeriodoAsync(periodo);
            return itens.Select(i => MapToItemCardapioDTO(i));
        }

        public async Task<SugestaoChefeDTO> GetSugestaoChefeAsync()
        {
            var hoje = DateTime.Today;

            var sugestaoAlmoco = await _itemCardapioRepository.GetSugestaoChefeByPeriodoAsync(Periodo.Almoco, hoje);
            var sugestaoJantar = await _itemCardapioRepository.GetSugestaoChefeByPeriodoAsync(Periodo.Jantar, hoje);

            return new SugestaoChefeDTO
            {
                Almoco = sugestaoAlmoco != null ? MapToItemCardapioDTO(sugestaoAlmoco) : null,
                Jantar = sugestaoJantar != null ? MapToItemCardapioDTO(sugestaoJantar) : null,
                Data = hoje
            };
        }

        public async Task<ItemCardapioDTO> GetItemByIdAsync(int id)
        {
            var item = await _itemCardapioRepository.GetByIdAsync(id);
            return item != null ? MapToItemCardapioDTO(item) : null;
        }

        public async Task AtualizarSugestoesDiariasAsync()
        {
            await _itemCardapioRepository.AtualizarSugestoesDiariasAsync();
        }

        private ItemCardapioDTO MapToItemCardapioDTO(ItemCardapio item)
        {
            var precoComDesconto = item.IsSugestaoChefe && item.DataSugestao == DateTime.Today
                ? item.PrecoBase * 0.8m
                : item.PrecoBase;

            return new ItemCardapioDTO
            {
                Id = item.Id,
                Nome = item.Nome,
                Descricao = item.Descricao,
                PrecoBase = item.PrecoBase,
                PrecoComDesconto = precoComDesconto,
                Periodo = item.Periodo,
                IsSugestaoChefe = item.IsSugestaoChefe && item.DataSugestao == DateTime.Today,
                Ingredientes = item.Ingredientes?.Select(ii => ii.Ingrediente.Nome).ToList() ?? new List<string>()
            };
        }
    }
}