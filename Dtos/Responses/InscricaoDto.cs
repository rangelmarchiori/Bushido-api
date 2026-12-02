namespace Bushido.Dtos.Responses
{
    public class InscricaoResponseDto
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public int KohaiId { get; set; }
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public string Faixa { get; set; } = string.Empty;
        public int Idade { get; set; }
        public int SexoId { get; set; }
        public DateTime DataInscricao { get; set; }
    }
    public class EventoKohaiResponseDto
    {
        public int KohaiId { get; set; }
        public string Identificacao { get; set; } = string.Empty;
        public bool Status { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Dojo { get; set; } = string.Empty;
        public List<InscricaoResumoDto> Categorias { get; set; } = new();
    }
}
