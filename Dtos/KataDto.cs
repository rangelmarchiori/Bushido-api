using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class KataDto
    {
        [Required(ErrorMessage = "O campo 'eventoId' é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "eventoId inválido")]
        public int EventoId { get; set; }

        [Required(ErrorMessage = "O campo 'categoriaId' é obrigatório")]
        [Range(1, int.MaxValue, ErrorMessage = "categoriaId inválido")]
        public int CategoriaId { get; set; }
    }

    public class KataUpdateDto : KataDto { }
}
