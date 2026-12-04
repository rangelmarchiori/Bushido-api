using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class EventoDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        [MinLength(3, ErrorMessage = "Obrigatório mínimo de 3 caracteres")]
        public required string Nome { get; set; }

        [Required] public DateOnly DataInicio { get; set; }
        public DateOnly DataTermino { get; set; }
        public TimeOnly HoraInicioPrevisto { get; set; }
        public TimeOnly HoraFimPrevisto { get; set; }

        [Required(ErrorMessage = "O campo 'tipo' é obrigatório")]
        public required string Tipo { get; set; }

        public string? Convidados { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Valor não pode ser negativo")]
        public decimal Valor { get; set; }
    }

    public class EventoUpdateDto : EventoDto { }
}
