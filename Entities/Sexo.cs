using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("sexo_biologico")]
    public class Sexo
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        public virtual ICollection<Categoria> Categorias { get; set; } = new List<Categoria>();
        public virtual ICollection<Kohai> Kohais { get; set; } = new List<Kohai>();
    }
}
