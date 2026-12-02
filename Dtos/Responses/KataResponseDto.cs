namespace Bushido.Dtos.Responses
{
    public class KataResponseDto
    {
        public int Id { get; set; }

        public int EventoId { get; set; }
        public string? EventoNome { get; set; }

        public int CategoriaId { get; set; }
        public string? CategoriaNome { get; set; }

        public string? Chave { get; set; }
    }
}
