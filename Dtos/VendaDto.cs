using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class VendaDto
    {
        [Required] public int KohaiId { get; set; }
        public DateOnly DataCompra { get; set; }
        public DateOnly? DataPrevistaRecebimento { get; set; }
        public string? CodigoReferencia { get; set; }
        public string? CategoriaVenda { get; set; }
        public string? Observacao { get; set; }

        [Required, MinLength(1, ErrorMessage = "Informe ao menos um evento")]
        public required List<ItemVendaDto> Itens { get; set; }
    }

    public class ItemVendaDto
    {
        [Required] public int EventoId { get; set; }
        [Range(1, 20)] public int QuantidadeEvento { get; set; } = 1;
        [Range(0, double.MaxValue)] public decimal ValorDesconto { get; set; }
    }

    public class PagamentoDto
    {
        [Required] public required string TipoPagamento { get; set; }
        [Range(0.01, double.MaxValue)] public decimal ValorPagar { get; set; }
        [Required] public required string CondicaoPagamento { get; set; }
        public DateOnly VencimentoPagamento { get; set; }
    }
}
