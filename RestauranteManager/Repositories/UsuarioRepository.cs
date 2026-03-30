using Microsoft.EntityFrameworkCore;
using RestauranteManager.Data;
using RestauranteManager.Models;

namespace RestauranteManager.Repositories
{
    public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Usuario> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Usuario> GetUsuarioComEnderecosAsync(int id)
        {
            return await _dbSet
                .Include(u => u.Enderecos)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> EmailExisteAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }
    }
}