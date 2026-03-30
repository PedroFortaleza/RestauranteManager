using Microsoft.AspNetCore.Mvc;
using RestauranteManager.Enums;
using RestauranteManager.Services;

namespace RestauranteManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CardapioController : ControllerBase
    {
        private readonly ICardapioService _cardapioService;

        public CardapioController(ICardapioService cardapioService)
        {
            _cardapioService = cardapioService;
        }

        [HttpGet("almoco")]
        public async Task<IActionResult> GetCardapioAlmoco()
        {
            var itens = await _cardapioService.GetItensByPeriodoAsync(Periodo.Almoco);
            return Ok(itens);
        }

        [HttpGet("jantar")]
        public async Task<IActionResult> GetCardapioJantar()
        {
            var itens = await _cardapioService.GetItensByPeriodoAsync(Periodo.Jantar);
            return Ok(itens);
        }

        [HttpGet("sugestao-chefe")]
        public async Task<IActionResult> GetSugestaoChefe()
        {
            var sugestao = await _cardapioService.GetSugestaoChefeAsync();
            return Ok(sugestao);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetItemById(int id)
        {
            var item = await _cardapioService.GetItemByIdAsync(id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }
    }
}