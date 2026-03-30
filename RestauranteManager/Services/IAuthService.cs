using RestauranteManager.DTOs;

namespace RestauranteManager.Services
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> LoginAsync(LoginDTO loginDTO);
        Task<LoginResponseDTO> RegisterAsync(RegisterDTO registerDTO);
        Task<bool> EmailExisteAsync(string email);
        string GerarToken(UsuarioDTO usuario);
    }
}