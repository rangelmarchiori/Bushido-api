using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("evento_kohai")]
    public class EventoKohai
    {
        [Column("evento_fk")]
        public int EventoId { get; set; }
        public virtual Evento Evento { get; set; } = null!;

        [Column("kohai_fk")]
        public int KohaiId { get; set; }
        public virtual Kohai Kohai { get; set; } = null!;
	

        [Column("identificacao")]
        public string Identificacao { get; set; } = string.Empty;

        [Column("status")]
        public bool Status { get; set; } = true;
    }
}
