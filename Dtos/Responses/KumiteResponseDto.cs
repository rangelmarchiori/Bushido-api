namespace Bushido.Dtos.Responses
{
    public class KumiteResponseDto
    {
        public int Id { get; set; }

        public int EventoId { get; set; }
        public string? EventoNome { get; set; }

        public int CategoriaId { get; set; }
        public string? CategoriaNome { get; set; }

        public string Tipo { get; set; } = string.Empty;

        public int Fase { get; set; }
        public int Posicao { get; set; }

        public int? Kohai1Id { get; set; }
        public string? Kohai1Nome { get; set; }

        public int? Kohai2Id { get; set; }
        public string? Kohai2Nome { get; set; }

        public int? VencedorId { get; set; }
        public string? VencedorNome { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
