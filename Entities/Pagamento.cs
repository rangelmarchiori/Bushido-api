using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("pagamentos"), PrimaryKey(nameof(Id))]
    public class Pagamento
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("tipo_pagamento")]
        public string TipoPagamento { get; set; } = string.Empty;

        [Column("valor_pagar")]
        public decimal ValorPagar { get; set; }

        [Column("condicao_pagamento")]
        public string CondicaoPagamento { get; set; } = string.Empty;

        [Column("vencimento_pagamento")]
        public DateOnly VencimentoPagamento { get; set; }

        [Column("pago")]
        public bool Pago { get; set; }


        [Column("venda_fk")]
        public int VendaId { get; set; }
        public virtual Venda? Venda { get; set; }
    }
}
