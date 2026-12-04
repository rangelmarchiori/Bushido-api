using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("inscricao_categoria")]
    public class InscricaoCategoria
    {
	[Column("id")]             public int Id { get; set; }
	[Column("evento_fk")]      public int EventoId { get; set; }
	[Column("kohai_fk")]       public int KohaiId { get; set; }
	[Column("categoria_fk")]   public int CategoriaId { get; set; }
	[Column("data_inscricao")] public DateTime DataInscricao { get; set; } = DateTime.Now;

	public virtual EventoKohai EventoKohai { get; set; } = null!;
	public virtual CategoriaEvento CategoriaEvento { get; set; } = null!;
    }

}
