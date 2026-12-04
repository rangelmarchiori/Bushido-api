using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("evento_kohai")]
    public class EventoKohai
    {
	[Column("evento_fk")]     public int EventoId { get; set; }
	[Column("kohai_fk")]      public int KohaiId { get; set; }
	[Column("identificacao")] public string Identificacao { get; set; } = string.Empty;
	[Column("status")]        public bool Status { get; set; } = true;

	public virtual Evento Evento { get; set; } = null!;
	public virtual Kohai Kohai { get; set; } = null!;

	public virtual ICollection<InscricaoCategoria> Inscricoes { get; set; } = new List<InscricaoCategoria>();
    }

}
