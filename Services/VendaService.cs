using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class VendaService(BushidoDbContext context, IMapper mapper)
    {
        private readonly BushidoDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<VendaResponseDto>> FindAll()
            => await _context.Vendas
                .ProjectTo<VendaResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<VendaResponseDto?> FindById(int id)
            => await _context.Vendas
                .ProjectTo<VendaResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Venda> Create(VendaDto data)
        {
            _ = await _context.Kohais.FirstOrDefaultAsync(x => x.Id == data.KohaiId)
                ?? throw new Exception("Kohai não encontrado");

            var venda = new Venda
            {
                NumeroPedido = await GerarNumeroPedido(),
                DataCompra = data.DataCompra == default
                    ? DateOnly.FromDateTime(DateTime.Today)
                    : data.DataCompra,
                DataPrevistaRecebimento = data.DataPrevistaRecebimento,
                CodigoReferencia = data.CodigoReferencia,
                CategoriaVenda = data.CategoriaVenda,
                Observacao = data.Observacao,
                KohaiId = data.KohaiId
            };

            foreach (var item in data.Itens)
            {
                var evento = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == item.EventoId)
                    ?? throw new Exception($"Evento {item.EventoId} não encontrado");

                var total = evento.Valor * item.QuantidadeEvento - item.ValorDesconto;

                venda.EventoVendas.Add(new EventoVenda
                {
                    EventoId = evento.Id,
                    QuantidadeEvento = item.QuantidadeEvento,
                    ValorUnitario = evento.Valor,
                    ValorDesconto = item.ValorDesconto,
                    Total = total < 0 ? 0 : total
                });
            }

            if (venda.EventoVendas.Count == 0)
                throw new Exception("A venda precisa de pelo menos um evento");

            await _context.Vendas.AddAsync(venda);
            await _context.SaveChangesAsync();
            return venda;
        }

        public async Task<Pagamento> AddPagamento(int vendaId, PagamentoDto data)
        {
            var venda = await _context.Vendas
                .Include(x => x.EventoVendas)
                .Include(x => x.Pagamentos)
                .FirstOrDefaultAsync(x => x.Id == vendaId)
                ?? throw new Exception("Venda não encontrada");

            var totalVenda = venda.EventoVendas.Sum(x => x.Total);
            var jaPago = venda.Pagamentos.Sum(x => x.ValorPagar);
            var saldo = totalVenda - jaPago;

            if (data.ValorPagar > saldo)
                throw new Exception($"Valor excede o saldo devedor (saldo atual: {saldo:C})");

            var pagamento = _mapper.Map<Pagamento>(data);
            pagamento.VendaId = vendaId;

            await _context.Pagamentos.AddAsync(pagamento);
            await _context.SaveChangesAsync();
            return pagamento;
        }

        public async Task<Pagamento> ConfirmarPagamento(int pagamentoId)
        {
            var pagamento = await _context.Pagamentos
                .Include(x => x.Venda).ThenInclude(v => v!.EventoVendas)
                .FirstOrDefaultAsync(x => x.Id == pagamentoId)
                ?? throw new Exception("Pagamento não encontrado");

            if (pagamento.Pago)
                throw new Exception("Pagamento já confirmado");

            pagamento.Pago = true;

            // Se quitou tudo, registra o recebimento da venda
            var todosPagos = await _context.Pagamentos
                .Where(x => x.VendaId == pagamento.VendaId && x.Id != pagamento.Id)
                .AllAsync(x => x.Pago);

            var totalVenda = pagamento.Venda!.EventoVendas.Sum(x => x.Total);
            var totalPago = await _context.Pagamentos
                .Where(x => x.VendaId == pagamento.VendaId && x.Pago)
                .SumAsync(x => x.ValorPagar) + pagamento.ValorPagar;

            if (todosPagos || totalPago >= totalVenda)
            {
                pagamento.Venda.DataRecebimento = DateOnly.FromDateTime(DateTime.Today);
                pagamento.Venda.HoraRecebimento = TimeOnly.FromDateTime(DateTime.Now);
            }

            _context.Pagamentos.Update(pagamento);
            await _context.SaveChangesAsync();
            return pagamento;
        }

        public async Task Delete(int id)
        {
            var venda = await _context.Vendas
                .Include(x => x.Pagamentos)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new Exception("Venda não encontrada");

            if (venda.Pagamentos.Any(x => x.Pago))
                throw new Exception("Não é possível excluir: existem pagamentos confirmados");

            _context.Vendas.Remove(venda);
            await _context.SaveChangesAsync();
        }

        private async Task<string> GerarNumeroPedido()
        {
            var total = await _context.Vendas.CountAsync();
            return $"PED-{DateTime.Today:yyyyMM}-{total + 1:D4}";
        }
    }
}
