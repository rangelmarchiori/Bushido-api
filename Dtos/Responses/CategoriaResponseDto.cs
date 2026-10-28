namespace Bushido.Dtos.Responses
{
    public class CategoriaResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
        public string Faixa { get; set; } = string.Empty;
        public double? PesoMin { get; set; }
        public double? PesoMax { get; set; }
        public int TotalKohais { get; set; }
    }
}
