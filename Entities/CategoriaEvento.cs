using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("categoria_evento"), PrimaryKey(nameof(CategoriaId), nameof(EventoId))]
    public class CategoriaEvento
    {
        [Column("categoria_fk")]
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;

        [Column("evento_fk")]
        public int EventoId { get; set; }
        public Evento Evento { get; set; } = null!;
    }
}
