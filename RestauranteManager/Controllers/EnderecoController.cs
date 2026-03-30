using Microsoft.AspNetCore.Mvc;
using RestauranteManager.DTOs;
using RestauranteManager.Services;

namespace RestauranteManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnderecoController : ControllerBase
    {
        private readonly IEnderecoService _enderecoService;

        public EnderecoController(IEnderecoService enderecoService)
        {
            _enderecoService = enderecoService;
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarEndereco([FromBody] CreateEnderecoDTO enderecoDTO)
        {
            try
            {
                var endereco = await _enderecoService.AdicionarEnderecoAsync(enderecoDTO);
                return Ok(endereco);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> GetEnderecosByUsuario(int usuarioId)
        {
            var enderecos = await _enderecoService.GetEnderecosByUsuarioAsync(usuarioId);
            return Ok(enderecos);
        }

        [HttpDelete("{id}/usuario/{usuarioId}")]
        public async Task<IActionResult> DeleteEndereco(int id, int usuarioId)
        {
            try
            {
                var result = await _enderecoService.DeleteEnderecoAsync(id, usuarioId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/principal/usuario/{usuarioId}")]
        public async Task<IActionResult> SetEnderecoPrincipal(int id, int usuarioId)
        {
            try
            {
                var endereco = await _enderecoService.SetEnderecoPrincipalAsync(id, usuarioId);
                return Ok(endereco);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}