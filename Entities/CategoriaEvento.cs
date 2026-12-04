using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("categoria_evento")]
    public class CategoriaEvento
    {
	[Column("evento_fk")]    public int EventoId { get; set; }
	[Column("categoria_fk")] public int CategoriaId { get; set; }

	public virtual Evento Evento { get; set; } = null!;
	public virtual Categoria Categoria { get; set; } = null!;

	public virtual ICollection<InscricaoCategoria> Inscricoes { get; set; } = new List<InscricaoCategoria>();
    }

}
