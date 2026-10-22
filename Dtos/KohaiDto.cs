using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class KohaiDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        [MinLength(5, ErrorMessage = "Obrigatório mínimo de 5 caracteres")]
        public required string Nome { get; set; }

        [Required] public DateOnly DataNascimento { get; set; }
        [Required] public required string Faixa { get; set; }

        [Required(ErrorMessage = "O campo 'cpf' é obrigatório")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "CPF deve ter 11 dígitos")]
        public required string Cpf { get; set; }

        [Required, EmailAddress] public required string Email { get; set; }
        [Required] public required string Numero { get; set; }
        [Required] public required string Dojo { get; set; }
        [Range(1, 200)] public double Peso { get; set; }
        [Range(0.5, 2.5)] public double Altura { get; set; }
        [Required] public required string SexoBiologico { get; set; }
        public int? CategoriaId { get; set; }
    }

    public class KohaiUpdateDto : KohaiDto
    {
        public double? NovoPeso { get; set; }   
    }
}
