using RestauranteManager.Enums;

namespace RestauranteManager.DTOs
{
    public class ItemCardapioDTO
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal PrecoBase { get; set; }
        public decimal PrecoComDesconto { get; set; }
        public Periodo Periodo { get; set; }
        public bool IsSugestaoChefe { get; set; }
        public List<string> Ingredientes { get; set; }
    }

    public class SugestaoChefeDTO
    {
        public ItemCardapioDTO Almoco { get; set; }
        public ItemCardapioDTO Jantar { get; set; }
        public DateTime Data { get; set; }
    }
}