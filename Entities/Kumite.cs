using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("kumites")]
    public class Kumite
    {
	[Column("id")]           public int Id { get; set; }
	[Column("evento_fk")]    public int EventoId { get; set; }
	[Column("categoria_fk")] public int CategoriaId { get; set; }
	[Column("gerada_em")]    public DateTime GeradaEm { get; set; } = DateTime.Now;

	public virtual Evento Evento { get; set; } = null!;
	public virtual Categoria Categoria { get; set; } = null!;
	public virtual ICollection<LutaKumite> Lutas { get; set; } = new List<LutaKumite>();
    }

}

