namespace Bushido.Dtos.Responses
{
    public class KohaiResponseDto
    {
	public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string Faixa { get; set; } = string.Empty;
        public int SexoId { get; set; }
        public string Sexo { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Dojo { get; set; } = string.Empty;
        public double Peso { get; set; }
        public double Altura { get; set; }
    }
}
