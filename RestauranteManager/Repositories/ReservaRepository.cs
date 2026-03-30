using Microsoft.EntityFrameworkCore;
using RestauranteManager.Data;
using RestauranteManager.Models;

namespace RestauranteManager.Repositories
{
    public class ReservaRepository : Repository<Reserva>, IReservaRepository
    {
        public ReservaRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Reserva>> GetReservasByUsuarioAsync(int usuarioId)
        {
            return await _dbSet
                .Where(r => r.UsuarioId == usuarioId)
                .Include(r => r.Mesa)
                .Include(r => r.Usuario)
                .OrderByDescending(r => r.DataReserva)
                .ThenBy(r => r.Horario)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetReservasByDataAsync(DateTime data)
        {
            return await _dbSet
                .Where(r => r.DataReserva.Date == data.Date)
                .Include(r => r.Mesa)
                .Include(r => r.Usuario)
                .ToListAsync();
        }

        public async Task<bool> VerificarDisponibilidadeMesaAsync(DateTime data, TimeSpan horario, int numeroPessoas)
        {
            var mesasOcupadas = await _dbSet
                .Where(r => r.DataReserva.Date == data.Date &&
                           r.Horario == horario &&
                           r.Status == "Confirmada")
                .Select(r => r.MesaId)
                .ToListAsync();

            var mesasDisponiveis = await _context.Mesas
                .Where(m => !mesasOcupadas.Contains(m.Id) && m.Capacidade >= numeroPessoas && m.Ativa)
                .FirstOrDefaultAsync();

            return mesasDisponiveis != null;
        }

        public async Task<Reserva> GetReservaCompletaAsync(int reservaId)
        {
            return await _dbSet
                .Include(r => r.Usuario)
                .Include(r => r.Mesa)
                .FirstOrDefaultAsync(r => r.Id == reservaId);
        }

        public async Task<IEnumerable<Reserva>> GetReservasByPeriodoAsync(DateTime inicio, DateTime fim)
        {
            return await _dbSet
                .Where(r => r.DataReserva >= inicio && r.DataReserva <= fim)
                .Include(r => r.Usuario)
                .Include(r => r.Mesa)
                .ToListAsync();
        }
        public async Task<Mesa> GetMesaDisponivelAsync(DateTime data, TimeSpan horario, int numeroPessoas)
        {
            var mesasOcupadas = await _dbSet
                .Where(r => r.DataReserva.Date == data.Date &&
                           r.Horario == horario &&
                           r.Status == "Confirmada")
                .Select(r => r.MesaId)
                .ToListAsync();

            var mesaDisponivel = await _context.Mesas
                .Where(m => !mesasOcupadas.Contains(m.Id) && m.Capacidade >= numeroPessoas && m.Ativa)
                .OrderBy(m => m.Capacidade)
                .FirstOrDefaultAsync();

            return mesaDisponivel;
        }
       
    }
}