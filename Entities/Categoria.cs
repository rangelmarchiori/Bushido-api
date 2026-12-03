using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("categorias")]
    public class Categoria
    {
	[Column("id")]       public int Id { get; set; }
	[Column("nome")]     public string Nome { get; set; } = string.Empty;
	[Column("idade")]    public int Idade { get; set; }
	[Column("faixa")]    public string Faixa { get; set; } = string.Empty;
	[Column("peso_min")] public double PesoMin { get; set; }
	[Column("peso_max")] public double PesoMax { get; set; }

[Column("sexo_biologico_fk")] public int SexoId { get; set; }
public virtual Sexo Sexo { get; set; } = null!;

	public virtual ICollection<CategoriaEvento> CategoriaEventos { get; set; } = new List<CategoriaEvento>();
	public virtual ICollection<Kumite> Kumites { get; set; } = new List<Kumite>();
	public virtual ICollection<ChaveKata> ChavesKata { get; set; } = new List<ChaveKata>();
    }
}
