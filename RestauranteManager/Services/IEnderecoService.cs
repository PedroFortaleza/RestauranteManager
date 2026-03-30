using RestauranteManager.DTOs;

namespace RestauranteManager.Services
{
    public interface IEnderecoService
    {
        Task<EnderecoDTO> AdicionarEnderecoAsync(CreateEnderecoDTO enderecoDTO);
        Task<IEnumerable<EnderecoDTO>> GetEnderecosByUsuarioAsync(int usuarioId);
        Task<bool> DeleteEnderecoAsync(int enderecoId, int usuarioId);
        Task<EnderecoDTO> SetEnderecoPrincipalAsync(int enderecoId, int usuarioId);
    }
}