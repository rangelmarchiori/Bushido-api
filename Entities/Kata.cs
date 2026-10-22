using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("katas"), PrimaryKey(nameof(Id))]
    public class Kata
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("categoria_fk")]
        public int CategoriaId { get; set; }
        public virtual Categoria? Categoria { get; set; }

        [Column("evento_fk")]
        public int EventoId { get; set; }
        public virtual Evento? Evento { get; set; }

        [Column("chave")]
        public string? Chave { get; set; }
    }
}
