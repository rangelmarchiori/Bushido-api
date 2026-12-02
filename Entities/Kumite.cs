using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("kumites")]
    public class Kumite
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("evento_fk")]
        public int EventoId { get; set; }
        public virtual Evento Evento { get; set; } = null!;

        [Column("categoria_fk")]
        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; } = null!;

        [Column("fase")]
        public int Fase { get; set; }

        [Column("posicao")]
        public int Posicao { get; set; }

        [Column("status")]
        public string Status { get; set; } = "Pendente";

        [Column("kohai1_fk")]
        public int? Kohai1Id { get; set; }
        public virtual Kohai? Kohai1 { get; set; }

        [Column("tipo")]
	public string? Tipo { get; set; }


        [Column("kohai2_fk")]
        public int? Kohai2Id { get; set; }
        public virtual Kohai? Kohai2 { get; set; }

        [Column("vencedor_fk")]
        public int? VencedorId { get; set; }
        public virtual Kohai? Vencedor { get; set; }
    }
}
