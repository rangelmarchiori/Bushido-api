using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("vendas"), PrimaryKey(nameof(Id))]
    public class Venda
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("numero_pedido")]
        public string NumeroPedido { get; set; } = string.Empty;

        [Column("data_compra")]
        public DateOnly DataCompra { get; set; }

	//Depende se for projeto tem que validar se o pagamento foi efetuado 
        [Column("data_prevista_recebimento")]
        public DateOnly? DataPrevistaRecebimento { get; set; }

        [Column("data_recebimento")]
        public DateOnly? DataRecebimento { get; set; }

        [Column("hora_recebimento")]
        public TimeOnly? HoraRecebimento { get; set; }

        [Column("codigo_referencia")]
        public string? CodigoReferencia { get; set; }

        [Column("categoria_venda")]
        public string? CategoriaVenda { get; set; }

        [Column("observacao")]
        public string? Observacao { get; set; }

        [Column("kohai_fk")]
        public int KohaiId { get; set; }
        public virtual Kohai? Kohai { get; set; }

	public ICollection<EventoVenda> EventoVendas { get; set; } = new List<EventoVenda>();
	public ICollection<Pagamento> Pagamentos { get; set; } = new List<Pagamento>();

    }
}
