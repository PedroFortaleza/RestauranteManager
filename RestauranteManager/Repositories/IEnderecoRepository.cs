using RestauranteManager.Models;

namespace RestauranteManager.Repositories
{
    public interface IEnderecoRepository : IRepository<Endereco>
    {
        Task<IEnumerable<Endereco>> GetEnderecosByUsuarioAsync(int usuarioId);
        Task<Endereco> GetEnderecoPrincipalByUsuarioAsync(int usuarioId);
    }
}