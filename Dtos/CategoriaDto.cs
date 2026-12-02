using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class CategoriaDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        public required string Nome { get; set; }

        [Range(4, 100, ErrorMessage = "Idade deve estar entre 4 e 100")]
        public int Idade { get; set; }

        [Required(ErrorMessage = "O campo 'faixa' é obrigatório")]
        public required string Faixa { get; set; }

        [Range(0, 300)] public double? PesoMin { get; set; }
        [Range(0, 300)] public double? PesoMax { get; set; }

        [Range(1, 2, ErrorMessage = "Sexo biológico inválido (1 = Masculino, 2 = Feminino)")]
	public int SexoId { get; set; }
	

    }

    public class CategoriaUpdateDto : CategoriaDto { }
}
