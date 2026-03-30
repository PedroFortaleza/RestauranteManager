using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RestauranteManager.Models;

namespace RestauranteManager.Repositories
{
    public interface IReservaRepository : IRepository<Reserva>
    {
        Task<IEnumerable<Reserva>> GetReservasByUsuarioAsync(int usuarioId);
        Task<IEnumerable<Reserva>> GetReservasByDataAsync(DateTime data);
        Task<bool> VerificarDisponibilidadeMesaAsync(DateTime data, TimeSpan horario, int numeroPessoas);
        Task<Reserva> GetReservaCompletaAsync(int reservaId);
        Task<IEnumerable<Reserva>> GetReservasByPeriodoAsync(DateTime inicio, DateTime fim);
        Task<Mesa> GetMesaDisponivelAsync(DateTime data, TimeSpan horario, int numeroPessoas);
    }
}