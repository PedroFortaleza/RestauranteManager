namespace RestauranteManager.DTOs
{
    public class FaturamentoDTO
    {
        public string TipoAtendimento { get; set; }
        public decimal ValorTotal { get; set; }
        public int QuantidadePedidos { get; set; }
    }

    public class ItemMaisVendidoDTO
    {
        public int ItemId { get; set; }
        public string NomeItem { get; set; }
        public int QuantidadeVendida { get; set; }
        public decimal ValorTotalVendido { get; set; }
        public bool FoiSugestaoChefe { get; set; }
    }

    public class RelatorioFaturamentoDTO
    {
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public List<FaturamentoDTO> FaturamentoPorTipo { get; set; }
        public decimal TotalGeral { get; set; }
    }
}
