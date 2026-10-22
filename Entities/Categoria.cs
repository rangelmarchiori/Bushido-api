using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("categorias"), PrimaryKey(nameof(Id))]
    public class Categoria
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("idade")]
        public int Idade { get; set; }

        [Column("faixa")]
        public string Faixa { get; set; } = string.Empty;

	// adicionado peso minimo e peso maximo pq depende da categoria (validar)
        [Column("peso_min")]
        public double? PesoMin { get; set; }

        [Column("peso_max")]
        public double? PesoMax { get; set; }

	public ICollection<Kohai> Kohais { get; set; } = new List<Kohai>();
	public ICollection<CategoriaEvento> CategoriaEventos { get; set; } = new List<CategoriaEvento>();

    }
}
