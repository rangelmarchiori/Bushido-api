using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("kohais"), PrimaryKey(nameof(Id))]
    public class Kohai
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("data_nascimento")]
        public DateOnly DataNascimento { get; set; }

        [Column("faixa")]
        public string Faixa { get; set; } = "Branca";

        [Column("cpf")]
        public string Cpf { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("numero")]
        public string Numero { get; set; } = string.Empty;

        [Column("dojo")]
        public string Dojo { get; set; } = string.Empty;

        [Column("peso")]
        public double Peso { get; set; }

        [Column("altura")]
        public double Altura { get; set; }
	[Column("sexo_biologico_fk")] public int SexoId { get; set; }
	public virtual Sexo Sexo { get; set; } = null!;

	public virtual ICollection<EventoKohai> EventoKohais { get; set; } = new List<EventoKohai>();

	

        [Column("categoria_fk")]
        public int? CategoriaId { get; set; }
        public virtual Categoria? Categoria { get; set; }


        public ICollection<EventoKohai> EventoKohais { get; set; } = new List<EventoKohai>();
	public ICollection<Venda> Vendas { get; set; } = new List<Venda>();

    }
}
