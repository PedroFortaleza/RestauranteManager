using Microsoft.AspNetCore.Mvc;
using RestauranteManager.DTOs;
using RestauranteManager.Services;

namespace RestauranteManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.RegisterAsync(registerDTO);

            if (!result.Sucesso)
                return BadRequest(new { message = result.Mensagem });

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authService.LoginAsync(loginDTO);

            if (!result.Sucesso)
                return Unauthorized(new { message = result.Mensagem });

            return Ok(result);
        }

        [HttpGet("check-email")]
        public async Task<IActionResult> CheckEmail([FromQuery] string email)
        {
            var existe = await _authService.EmailExisteAsync(email);
            return Ok(new { existe });
        }
    }
}