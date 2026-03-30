using RestauranteManager.DTOs;
using RestauranteManager.Models;
using RestauranteManager.Repositories;
using RestauranteManager.Enums;

namespace RestauranteManager.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IItemCardapioRepository _itemCardapioRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IEnderecoRepository _enderecoRepository;
        private readonly IConfiguration _configuration;

        public PedidoService(
            IPedidoRepository pedidoRepository,
            IItemCardapioRepository itemCardapioRepository,
            IUsuarioRepository usuarioRepository,
            IEnderecoRepository enderecoRepository,
            IConfiguration configuration)
        {
            _pedidoRepository = pedidoRepository;
            _itemCardapioRepository = itemCardapioRepository;
            _usuarioRepository = usuarioRepository;
            _enderecoRepository = enderecoRepository;
            _configuration = configuration;
        }

        public async Task<PedidoResponseDTO> CriarPedidoAsync(CriarPedidoDTO pedidoDTO)
        {
            // Validar usuário
            var usuario = await _usuarioRepository.GetByIdAsync(pedidoDTO.UsuarioId);
            if (usuario == null)
                throw new Exception("Usuário não encontrado");

            // Validar itens
            var itensPedido = new List<ItemPedido>();
            decimal subtotal = 0;
            var hoje = DateTime.Today;
            var horaAtual = DateTime.Now.Hour;

            foreach (var itemDTO in pedidoDTO.Itens)
            {
                var itemCardapio = await _itemCardapioRepository.GetByIdAsync(itemDTO.ItemCardapioId);
                if (itemCardapio == null)
                    throw new Exception($"Item {itemDTO.ItemCardapioId} não encontrado");

                // Verificar se o item pertence ao período correto
                var periodoPedido = horaAtual < 16 ? Periodo.Almoco : Periodo.Jantar;
                if (itemCardapio.Periodo != periodoPedido)
                    throw new Exception($"Item {itemCardapio.Nome} não está disponível para este período");

                decimal precoUnitario = itemCardapio.PrecoBase;
                bool aplicouDesconto = false;

                // Aplicar desconto se for sugestão do chefe
                if (itemCardapio.IsSugestaoChefe && itemCardapio.DataSugestao == hoje)
                {
                    precoUnitario = precoUnitario * 0.8m; // 20% de desconto
                    aplicouDesconto = true;
                }

                var subtotalItem = precoUnitario * itemDTO.Quantidade;
                subtotal += subtotalItem;

                itensPedido.Add(new ItemPedido
                {
                    ItemCardapioId = itemDTO.ItemCardapioId,
                    Quantidade = itemDTO.Quantidade,
                    PrecoUnitario = precoUnitario,
                    Subtotal = subtotalItem,
                    AplicouDescontoSugestao = aplicouDesconto
                });
            }

            // Calcular taxa de entrega
            decimal taxaEntrega = 0;
            if (pedidoDTO.TipoAtendimento != TipoAtendimento.Presencial)
            {
                taxaEntrega = await CalcularTaxaEntregaAsync(pedidoDTO.TipoAtendimento, subtotal, horaAtual);
            }

            // Validar endereço para delivery
            if (pedidoDTO.TipoAtendimento != TipoAtendimento.Presencial)
            {
                if (!pedidoDTO.EnderecoId.HasValue)
                    throw new Exception("Endereço de entrega é obrigatório para delivery");

                var endereco = await _enderecoRepository.GetByIdAsync(pedidoDTO.EnderecoId.Value);
                if (endereco == null || endereco.UsuarioId != pedidoDTO.UsuarioId)
                    throw new Exception("Endereço inválido");
            }

            // Criar pedido
            var pedido = new Pedido
            {
                UsuarioId = pedidoDTO.UsuarioId,
                DataPedido = DateTime.Now,
                TipoAtendimento = pedidoDTO.TipoAtendimento,
                Subtotal = subtotal,
                TaxaEntrega = taxaEntrega,
                DescontoTotal = subtotal - itensPedido.Sum(i => i.Subtotal),
                ValorTotal = subtotal + taxaEntrega,
                Status = "Pendente",
                EnderecoEntregaId = pedidoDTO.EnderecoId,
                ItensPedido = itensPedido
            };

            await _pedidoRepository.AddAsync(pedido);
            await _pedidoRepository.SaveChangesAsync();

            return await GetPedidoByIdAsync(pedido.Id);
        }

        public async Task<PedidoResponseDTO> GetPedidoByIdAsync(int pedidoId)
        {
            var pedido = await _pedidoRepository.GetPedidoCompletoAsync(pedidoId);
            if (pedido == null)
                return null;

            return MapToPedidoResponseDTO(pedido);
        }

        public async Task<IEnumerable<PedidoResponseDTO>> GetPedidosByUsuarioAsync(int usuarioId)
        {
            var pedidos = await _pedidoRepository.GetPedidosByUsuarioAsync(usuarioId);
            return pedidos.Select(p => MapToPedidoResponseDTO(p));
        }

        public async Task<RelatorioFaturamentoDTO> GetFaturamentoPorPeriodoAsync(DateTime inicio, DateTime fim)
        {
            var faturamentoPorTipo = new List<FaturamentoDTO>();
            decimal totalGeral = 0;

            foreach (TipoAtendimento tipo in Enum.GetValues(typeof(TipoAtendimento)))
            {
                var pedidos = await _pedidoRepository.GetPedidosPorTipoAsync(inicio, fim, tipo);
                var valorTotal = pedidos.Sum(p => p.ValorTotal);
                totalGeral += valorTotal;

                faturamentoPorTipo.Add(new FaturamentoDTO
                {
                    TipoAtendimento = tipo.ToString(),
                    ValorTotal = valorTotal,
                    QuantidadePedidos = pedidos.Count()
                });
            }

            return new RelatorioFaturamentoDTO
            {
                DataInicio = inicio,
                DataFim = fim,
                FaturamentoPorTipo = faturamentoPorTipo,
                TotalGeral = totalGeral
            };
        }

        public async Task<IEnumerable<ItemMaisVendidoDTO>> GetItensMaisVendidosAsync(DateTime inicio, DateTime fim)
        {
            var pedidos = await _pedidoRepository.GetPedidosByPeriodoAsync(inicio, fim);

            var itensVendidos = pedidos
                .SelectMany(p => p.ItensPedido)
                .GroupBy(ip => new { ip.ItemCardapioId, ip.ItemCardapio.Nome, ip.AplicouDescontoSugestao })
                .Select(g => new ItemMaisVendidoDTO
                {
                    ItemId = g.Key.ItemCardapioId,
                    NomeItem = g.Key.Nome,
                    QuantidadeVendida = g.Sum(ip => ip.Quantidade),
                    ValorTotalVendido = g.Sum(ip => ip.Subtotal),
                    FoiSugestaoChefe = g.Key.AplicouDescontoSugestao
                })
                .OrderByDescending(i => i.QuantidadeVendida)
                .Take(10)
                .ToList();

            return itensVendidos;
        }

        public async Task<decimal> CalcularTaxaEntregaAsync(TipoAtendimento tipo, decimal subtotal, int hora)
        {
            if (tipo == TipoAtendimento.DeliveryProprio)
            {
                // Taxa fixa do restaurante
                var taxaFixa = _configuration.GetValue<decimal>("Delivery:TaxaFixaProprio", 10.00m);
                return taxaFixa;
            }
            else if (tipo == TipoAtendimento.DeliveryAplicativo)
            {
                // Comissão: 4% durante o dia, 6% à noite
                var percentual = hora >= 18 || hora < 6 ? 0.06m : 0.04m;
                return subtotal * percentual;
            }

            return 0m; // Retorna 0 para Presencial
        }

        private PedidoResponseDTO MapToPedidoResponseDTO(Pedido pedido)
        {
            return new PedidoResponseDTO
            {
                Id = pedido.Id,
                DataPedido = pedido.DataPedido,
                TipoAtendimento = pedido.TipoAtendimento,
                Subtotal = pedido.Subtotal,
                TaxaEntrega = pedido.TaxaEntrega,
                DescontoTotal = pedido.DescontoTotal,
                ValorTotal = pedido.ValorTotal,
                Status = pedido.Status,
                EnderecoEntrega = pedido.EnderecoEntrega != null ? new EnderecoDTO
                {
                    Id = pedido.EnderecoEntrega.Id,
                    Logradouro = pedido.EnderecoEntrega.Logradouro,
                    Numero = pedido.EnderecoEntrega.Numero,
                    Complemento = pedido.EnderecoEntrega.Complemento,
                    Bairro = pedido.EnderecoEntrega.Bairro,
                    Cidade = pedido.EnderecoEntrega.Cidade,
                    Estado = pedido.EnderecoEntrega.Estado,
                    CEP = pedido.EnderecoEntrega.CEP
                } : null,
                Itens = pedido.ItensPedido.Select(ip => new ItemPedidoResponseDTO
                {
                    NomeItem = ip.ItemCardapio.Nome,
                    Quantidade = ip.Quantidade,
                    PrecoUnitario = ip.PrecoUnitario,
                    Subtotal = ip.Subtotal,
                    AplicouDesconto = ip.AplicouDescontoSugestao
                }).ToList()
            };
        }
    }
}