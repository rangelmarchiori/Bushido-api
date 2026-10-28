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

}
