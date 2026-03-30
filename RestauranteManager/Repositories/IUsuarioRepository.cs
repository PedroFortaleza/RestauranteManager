using RestauranteManager.Models;

namespace RestauranteManager.Repositories
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<Usuario> GetByEmailAsync(string email);
        Task<Usuario> GetUsuarioComEnderecosAsync(int id);
        Task<bool> EmailExisteAsync(string email);
    }
}