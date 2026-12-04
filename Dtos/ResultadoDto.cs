using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class ResultadoKumiteDto
    {
        [Required] public string VencedorLado { get; set; } = string.Empty;
        public int? PlacarA { get; set; }
        public int? PlacarB { get; set; }
    }

    public class ResultadoKataDto
    {
        [Required] public string KataA { get; set; } = string.Empty;
        [Required] public string KataB { get; set; } = string.Empty;

        [Required, MinLength(5), MaxLength(7)]
        public decimal[] NotasA { get; set; } = Array.Empty<decimal>();

        [Required, MinLength(5), MaxLength(7)]
        public decimal[] NotasB { get; set; } = Array.Empty<decimal>();
    }

    public class ResultadoRegistradoDto
    {
	public string Mensagem { get; set; } = "Resultado registrado.";
	public int LutaId { get; set; }
	public string VencedorLado { get; set; } = string.Empty;
	public int? PlacarA { get; set; }     
	public int? PlacarB { get; set; }     
	public int? VotosA { get; set; }
	public int? VotosB { get; set; }
	public decimal? MediaA { get; set; }
	public decimal? MediaB { get; set; }
    }
}
