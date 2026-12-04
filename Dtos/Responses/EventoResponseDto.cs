namespace Bushido.Dtos.Responses
{
    public class EventoResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public int TotalKohais { get; set; }
    }
}
