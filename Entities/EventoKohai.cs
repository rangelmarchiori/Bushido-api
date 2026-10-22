using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Bushido.Entities
{
    [Table("evento_kohai"), PrimaryKey(nameof(EventoId), nameof(KohaiId))]
    public class EventoKohai
    {
        [Column("evento_fk")]
        public int EventoId { get; set; }
        public Evento Evento { get; set; } = null!;

        [Column("kohai_fk")]
        public int KohaiId { get; set; }
        public Kohai Kohai { get; set; } = null!;

        [Column("identificacao")]
        public string Identificacao { get; set; } 

        [Column("status")]
        public bool Status { get; set; }
    }
}
