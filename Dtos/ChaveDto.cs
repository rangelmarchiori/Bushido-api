namespace Bushido.Dtos
{
    public class ChaveGeradaDto
    {
        public string Mensagem { get; set; } = string.Empty;
        public int Id { get; set; }
        public int Lutas { get; set; }
    }

    public class MensagemDto
    {
        public string Mensagem { get; set; } = string.Empty;
        public MensagemDto() { }
        public MensagemDto(string mensagem) => Mensagem = mensagem;
    }

    public class KumiteChaveDto
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public DateTime GeradaEm { get; set; }
        public List<KumiteRodadaDto> Rodadas { get; set; } = new();
    }

    public class KumiteRodadaDto
    {
        public int Rodada { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<LutaKumiteDto> Lutas { get; set; } = new();
    }

    public class LutaKumiteDto
    {
        public int Id { get; set; }
        public int Ordem { get; set; }
        public string AtletaA { get; set; } = "—";
        public string AtletaB { get; set; } = "—";
        public string? VencedorLado { get; set; }
        public int? PlacarA { get; set; }
        public int? PlacarB { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool EhBye { get; set; }
    }

    public class KataChaveDto
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public int CategoriaId { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public DateTime GeradaEm { get; set; }
        public List<KataRodadaDto> Rodadas { get; set; } = new();
    }

    public class KataRodadaDto
    {
        public int Rodada { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<LutaKataDto> Lutas { get; set; } = new();
    }

    public class LutaKataDto
    {
        public int Id { get; set; }
        public int Ordem { get; set; }
        public string AtletaA { get; set; } = "—";
        public string AtletaB { get; set; } = "—";
        public string? VencedorLado { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool EhBye { get; set; }
        public List<ApresentacaoKataDto> Apresentacoes { get; set; } = new();
    }

    public class ApresentacaoKataDto
    {
        public int InscricaoId { get; set; }
        public string Kata { get; set; } = string.Empty;
        public decimal[] Notas { get; set; } = Array.Empty<decimal>();
        public decimal Media { get; set; }
    }
}
