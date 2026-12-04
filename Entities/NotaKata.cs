using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("nota_kata")]
    public class NotaKata
    {
	[Column("id")]public int Id { get; set; }
	[Column("apresentacao_fk")] public int ApresentacaoId { get; set; }
	[Column("juiz")]public int Juiz { get; set; }
	[Column("nota", TypeName = "decimal(3,1)")] public decimal Nota { get; set; }

	public virtual ApresentacaoKata Apresentacao { get; set; } = null!;
    }
}
