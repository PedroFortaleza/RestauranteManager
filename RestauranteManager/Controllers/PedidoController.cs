using Microsoft.AspNetCore.Mvc;
using RestauranteManager.DTOs;
using RestauranteManager.Services;

namespace RestauranteManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService)
        {
            _pedidoService = pedidoService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarPedido([FromBody] CriarPedidoDTO pedidoDTO)
        {
            try
            {
                var pedido = await _pedidoService.CriarPedidoAsync(pedidoDTO);
                return Ok(pedido);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetPedidosByUsuario(int usuarioId)
        {
            var pedidos = await _pedidoService.GetPedidosByUsuarioAsync(usuarioId);
            return Ok(pedidos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPedidoById(int id)
        {
            var pedido = await _pedidoService.GetPedidoByIdAsync(id);
            if (pedido == null)
                return NotFound();
            return Ok(pedido);
        }

        [HttpGet("relatorio/faturamento")]
        public async Task<IActionResult> GetFaturamento([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            var relatorio = await _pedidoService.GetFaturamentoPorPeriodoAsync(inicio, fim);
            return Ok(relatorio);
        }

        [HttpGet("relatorio/mais-vendidos")]
        public async Task<IActionResult> GetItensMaisVendidos([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            var itens = await _pedidoService.GetItensMaisVendidosAsync(inicio, fim);
            return Ok(itens);
        }
    }
}
