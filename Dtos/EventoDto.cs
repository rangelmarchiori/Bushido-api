using System.ComponentModel.DataAnnotations;

namespace Bushido.Dtos
{
    public class EventoDto
    {
        public required string Nome { get; set; }
        public DateOnly DataInicio { get; set; }
        public DateOnly DataTermino { get; set; }
        public required string Tipo { get; set; }
        public decimal Valor { get; set; }
    }

    public class CategoriaDto
    {
        public required string Nome { get; set; }
        public int Idade { get; set; }
        public required string Faixa { get; set; }
    }
}
