using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Bushido.Entities
{
    [Table("apresentacao_kata")]
    public class ApresentacaoKata
    {
	[Column("id")] public int Id { get; set; }
	[Column("luta_kata_fk")] public int LutaKataId { get; set; }
	[Column("inscricao_fk")] public int InscricaoId { get; set; }
	[Column("kata")] public string Kata { get; set; } = string.Empty;
    
	public virtual LutaKata LutaKata { get; set; } = null!;
	public virtual InscricaoCategoria Inscricao { get; set; } = null!;
	public virtual ICollection<NotaKata> Notas { get; set; } = new List<NotaKata>();
}
}
