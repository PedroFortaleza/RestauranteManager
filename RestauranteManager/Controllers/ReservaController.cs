using Microsoft.AspNetCore.Mvc;
using RestauranteManager.DTOs;
using RestauranteManager.Services;

namespace RestauranteManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservaController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ReservaController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpPost]
        public async Task<IActionResult> CriarReserva([FromBody] CriarReservaDTO reservaDTO)
        {
            try
            {
                var reserva = await _reservaService.CriarReservaAsync(reservaDTO);
                return Ok(reserva);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}/usuario/{usuarioId}")]
        public async Task<IActionResult> CancelarReserva(int id, int usuarioId)
        {
            try
            {
                var reserva = await _reservaService.CancelarReservaAsync(id, usuarioId);
                return Ok(reserva);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetReservasByUsuario(int usuarioId)
        {
            var reservas = await _reservaService.GetReservasByUsuarioAsync(usuarioId);
            return Ok(reservas);
        }

        [HttpGet("data/{data}")]
        public async Task<IActionResult> GetReservasByData(DateTime data)
        {
            var reservas = await _reservaService.GetReservasByDataAsync(data);
            return Ok(reservas);
        }

        [HttpGet("disponibilidade")]
        public async Task<IActionResult> VerificarDisponibilidade(
            [FromQuery] DateTime data,
            [FromQuery] TimeSpan horario,
            [FromQuery] int numeroPessoas)
        {
            var disponivel = await _reservaService.VerificarDisponibilidadeAsync(data, horario, numeroPessoas);
            return Ok(new { disponivel });
        }
    }
}