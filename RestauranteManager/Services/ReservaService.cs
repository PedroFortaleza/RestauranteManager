using RestauranteManager.DTOs;
using RestauranteManager.Models;
using RestauranteManager.Repositories;

namespace RestauranteManager.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaRepository _reservaRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public ReservaService(IReservaRepository reservaRepository, IUsuarioRepository usuarioRepository)
        {
            _reservaRepository = reservaRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<ReservaResponseDTO> CriarReservaAsync(CriarReservaDTO reservaDTO)
        {
            // Validar usuário
            var usuario = await _usuarioRepository.GetByIdAsync(reservaDTO.UsuarioId);
            if (usuario == null)
                throw new Exception("Usuário não encontrado");

            // Validar horário (jantar: 19h às 22h)
            if (reservaDTO.Horario < TimeSpan.FromHours(19) || reservaDTO.Horario > TimeSpan.FromHours(22))
                throw new Exception("Reservas só podem ser feitas para o horário de jantar (19h às 22h)");

            // Validar data (não pode ser passado)
            if (reservaDTO.DataReserva.Date < DateTime.Today)
                throw new Exception("Não é possível reservar para datas passadas");

            // Verificar disponibilidade
            var disponivel = await VerificarDisponibilidadeAsync(
                reservaDTO.DataReserva,
                reservaDTO.Horario,
                reservaDTO.NumeroPessoas);

            if (!disponivel)
                throw new Exception("Não há mesas disponíveis para este horário e quantidade de pessoas");

            // Buscar uma mesa disponível
            var mesa = await _reservaRepository.GetMesaDisponivelAsync(
                reservaDTO.DataReserva,
                reservaDTO.Horario,
                reservaDTO.NumeroPessoas);

            // Criar reserva
            var reserva = new Reserva
            {
                UsuarioId = reservaDTO.UsuarioId,
                DataReserva = reservaDTO.DataReserva,
                Horario = reservaDTO.Horario,
                NumeroPessoas = reservaDTO.NumeroPessoas,
                MesaId = mesa?.Id,
                CodigoConfirmacao = await GerarCodigoConfirmacao(),
                Status = "Confirmada",
                DataCriacao = DateTime.Now
            };

            await _reservaRepository.AddAsync(reserva);
            await _reservaRepository.SaveChangesAsync();

            return await GetReservaByIdAsync(reserva.Id);
        }

        public async Task<ReservaResponseDTO> CancelarReservaAsync(int reservaId, int usuarioId)
        {
            var reserva = await _reservaRepository.GetReservaCompletaAsync(reservaId);

            if (reserva == null)
                throw new Exception("Reserva não encontrada");

            if (reserva.UsuarioId != usuarioId)
                throw new Exception("Você não tem permissão para cancelar esta reserva");

            if (reserva.Status == "Cancelada")
                throw new Exception("Reserva já está cancelada");

            reserva.Status = "Cancelada";
            _reservaRepository.Update(reserva);
            await _reservaRepository.SaveChangesAsync();

            return MapToReservaResponseDTO(reserva);
        }

        public async Task<IEnumerable<ReservaResponseDTO>> GetReservasByUsuarioAsync(int usuarioId)
        {
            var reservas = await _reservaRepository.GetReservasByUsuarioAsync(usuarioId);
            return reservas.Select(r => MapToReservaResponseDTO(r));
        }

        public async Task<IEnumerable<ReservaResponseDTO>> GetReservasByDataAsync(DateTime data)
        {
            var reservas = await _reservaRepository.GetReservasByDataAsync(data);
            return reservas.Select(r => MapToReservaResponseDTO(r));
        }

        public async Task<bool> VerificarDisponibilidadeAsync(DateTime data, TimeSpan horario, int numeroPessoas)
        {
            return await _reservaRepository.VerificarDisponibilidadeMesaAsync(data, horario, numeroPessoas);
        }

        public async Task<string> GerarCodigoConfirmacao()
        {
            var codigo = $"RES-{DateTime.Now:yyyyMMddHHmmss}-{new Random().Next(1000, 9999)}";
            return await Task.FromResult(codigo);
        }

        private async Task<ReservaResponseDTO> GetReservaByIdAsync(int reservaId)
        {
            var reserva = await _reservaRepository.GetReservaCompletaAsync(reservaId);
            return MapToReservaResponseDTO(reserva);
        }

        private ReservaResponseDTO MapToReservaResponseDTO(Reserva reserva)
        {
            return new ReservaResponseDTO
            {
                Id = reserva.Id,
                DataReserva = reserva.DataReserva,
                Horario = reserva.Horario,
                NumeroPessoas = reserva.NumeroPessoas,
                MesaId = reserva.MesaId,
                NumeroMesa = reserva.Mesa?.Numero,
                CodigoConfirmacao = reserva.CodigoConfirmacao,
                Status = reserva.Status,
                NomeUsuario = reserva.Usuario?.Nome
            };
        }
    }
}