using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("evento_venda"), PrimaryKey(nameof(VendaId), nameof(EventoId))]
    public class EventoVenda
    {
        [Column("venda_fk")]
        public int VendaId { get; set; }
        public Venda Venda { get; set; } = null!;

        [Column("evento_fk")]
        public int EventoId { get; set; }
        public Evento Evento { get; set; } = null!;

        [Column("quantidade_evento")]
        public int QuantidadeEvento { get; set; }

        [Column("valor_unitario")]
        public decimal ValorUnitario { get; set; }

        [Column("total")]
        public decimal Total { get; set; }

        [Column("valor_desconto")]
        public decimal ValorDesconto { get; set; }
    }
}
