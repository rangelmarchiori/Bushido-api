using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bushido.Entities
{
    [Table("eventos"), PrimaryKey(nameof(Id))]
    public class Evento
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("nome")]
        public string Nome { get; set; } = string.Empty;

        [Column("data_inicio")]
        public DateOnly DataInicio { get; set; }

        [Column("data_termino")]
        public DateOnly DataTermino { get; set; }

        [Column("hora_inicio_previsto")]
        public TimeOnly HoraInicioPrevisto { get; set; }

        [Column("hora_fim_previsto")]
        public TimeOnly HoraFimPrevisto { get; set; }

        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Column("convidados")]
        public string? Convidados { get; set; }

        [Column("valor")]
        public decimal Valor { get; set; }

	public virtual ICollection<EventoKohai> EventoKohais { get; set; } = new List<EventoKohai>();
	public virtual ICollection<CategoriaEvento> CategoriaEventos { get; set; } = new List<CategoriaEvento>();
	public virtual ICollection<Kumite> Kumites { get; set; } = new List<Kumite>();
	public virtual ICollection<ChaveKata> ChavesKata { get; set; } = new List<ChaveKata>();
	public ICollection<EventoVenda> EventoVendas { get; set; } = new List<EventoVenda>();


    }
}
