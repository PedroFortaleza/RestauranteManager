using Microsoft.EntityFrameworkCore;
using RestauranteManager.Data;
using RestauranteManager.Models;

namespace RestauranteManager.Repositories
{
    public class EnderecoRepository : Repository<Endereco>, IEnderecoRepository
    {
        public EnderecoRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Endereco>> GetEnderecosByUsuarioAsync(int usuarioId)
        {
            return await _dbSet
                .Where(e => e.UsuarioId == usuarioId)
                .OrderByDescending(e => e.Principal)
                .ToListAsync();
        }

        public async Task<Endereco> GetEnderecoPrincipalByUsuarioAsync(int usuarioId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId && e.Principal);
        }
    }
}