using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class KohaiDto
    {
        [Required] public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        [Required] public string Faixa { get; set; } = string.Empty;
        [Required] public string SexoBiologico { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Dojo { get; set; } = string.Empty;
        public double Peso { get; set; }
        public double Altura { get; set; }
    }

    public class KohaiUpdateDto : KohaiDto
    {
        public double? NovoPeso { get; set; }   
    }
}
