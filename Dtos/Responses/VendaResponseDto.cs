namespace Bushido.Dtos.Responses
{
    public class VendaResponseDto
    {
        public int Id { get; set; }
        public string NumeroPedido { get; set; } = string.Empty;
        public DateOnly DataCompra { get; set; }
        public DateOnly? DataRecebimento { get; set; }
        public string? CodigoReferencia { get; set; }
        public string? Observacao { get; set; }
        public string? KohaiNome { get; set; }
        public decimal Total { get; set; }
        public decimal TotalPago { get; set; }
        public List<ItemVendaResponseDto> Itens { get; set; } = new();
        public List<PagamentoResponseDto> Pagamentos { get; set; } = new();
    }

    public class ItemVendaResponseDto
    {
        public int EventoId { get; set; }
        public string? EventoNome { get; set; }
        public int QuantidadeEvento { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Total { get; set; }
    }

    public class PagamentoResponseDto
    {
        public int Id { get; set; }
        public string TipoPagamento { get; set; } = string.Empty;
        public decimal ValorPagar { get; set; }
        public string CondicaoPagamento { get; set; } = string.Empty;
        public DateOnly VencimentoPagamento { get; set; }
        public bool Pago { get; set; }
    }
}
