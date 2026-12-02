using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class KumiteDto
    {
        [Required, Range(1, int.MaxValue)] public int EventoId { get; set; }
        [Required, Range(1, int.MaxValue)] public int CategoriaId { get; set; }

        [Required(ErrorMessage = "O campo 'tipo' é obrigatório")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tipo deve ter entre 3 e 50 caracteres")]
        public required string Tipo { get; set; }

        [Range(1, int.MaxValue)] public int Fase { get; set; } = 1;
        [Range(1, int.MaxValue)] public int Posicao { get; set; } = 1;

        public int? Kohai1Id { get; set; }
        public int? Kohai2Id { get; set; }
    }

    public class TipoKumiteDto
    {
        [Required(ErrorMessage = "O campo 'tipo' é obrigatório")]
        [StringLength(50, MinimumLength = 3)]
        public required string Tipo { get; set; }
    }

    public class ResultadoKumiteDto
    {
        [Required(ErrorMessage = "Informe o vencedor da luta")]
        [Range(1, int.MaxValue, ErrorMessage = "vencedorId inválido")]
        public int VencedorId { get; set; }
    }
}
