using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class InscricaoResumoDto
    {
        public int Id { get; set; }
        public int CategoriaId { get; set; }
        public string Nome { get; set; } = string.Empty;
    }
    public class AtletaCategoriaDto
    {
        public int Id { get; set; }
        public int KohaiId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Faixa { get; set; } = string.Empty;
        public double Peso { get; set; }
        public string Identificacao { get; set; } = string.Empty;
    }
}
