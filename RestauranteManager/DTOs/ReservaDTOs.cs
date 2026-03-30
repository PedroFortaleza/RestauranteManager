namespace RestauranteManager.DTOs
{
    public class CriarReservaDTO
    {
        public int UsuarioId { get; set; }
        public DateTime DataReserva { get; set; }
        public TimeSpan Horario { get; set; }
        public int NumeroPessoas { get; set; }
    }

    public class ReservaResponseDTO
    {
        public int Id { get; set; }
        public DateTime DataReserva { get; set; }
        public TimeSpan Horario { get; set; }
        public int NumeroPessoas { get; set; }
        public int? MesaId { get; set; }
        public int? NumeroMesa { get; set; }
        public string CodigoConfirmacao { get; set; }
        public string Status { get; set; }
        public string NomeUsuario { get; set; }
    }
}