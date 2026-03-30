using RestauranteManager.DTOs;

namespace RestauranteManager.Services
{
    public interface IReservaService
    {
        Task<ReservaResponseDTO> CriarReservaAsync(CriarReservaDTO reservaDTO);
        Task<ReservaResponseDTO> CancelarReservaAsync(int reservaId, int usuarioId);
        Task<IEnumerable<ReservaResponseDTO>> GetReservasByUsuarioAsync(int usuarioId);
        Task<IEnumerable<ReservaResponseDTO>> GetReservasByDataAsync(DateTime data);
        Task<bool> VerificarDisponibilidadeAsync(DateTime data, TimeSpan horario, int numeroPessoas);
        Task<string> GerarCodigoConfirmacao();
    }
}