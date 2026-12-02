using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Bushido.Entities
{
    [Table("luta_kumite")]
    public class LutaKumite
    {
	[Column("id")]        public int Id { get; set; }
	[Column("kumite_fk")] public int KumiteId { get; set; }
	[Column("rodada")]    public int Rodada { get; set; }
	[Column("ordem")]     public int Ordem { get; set; }
	[Column("inscricao_a_fk")] public int? InscricaoAId { get; set; }
	[Column("inscricao_b_fk")] public int? InscricaoBId { get; set; }
	
	[Column("vencedor_lado", TypeName = "char(1)")] public string? VencedorLado { get; set; }
	[Column("placar_a")] public int? PlacarA { get; set; }
	[Column("placar_b")] public int? PlacarB { get; set; }
	[Column("status")]   public StatusLuta Status { get; set; } = StatusLuta.Aguardando;
	
	public virtual Kumite Kumite { get; set; } = null!;
	public virtual InscricaoCategoria? InscricaoA { get; set; }
	public virtual InscricaoCategoria? InscricaoB { get; set; }
	[NotMapped] public bool EhBye
	=> Rodada == 1 && ((InscricaoAId is null) ^ (InscricaoBId is null));
    }
}
