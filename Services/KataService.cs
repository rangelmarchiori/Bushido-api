using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Bushido.Lib;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class KataService
    {
        private readonly BushidoDbContext _context;

        public KataService(BushidoDbContext context) => _context = context;

        public async Task<ChaveGeradaDto> GerarChave(int eventoId, int categoriaId)
        {
            if (!await _context.CategoriaEventos.AnyAsync(ce =>
                    ce.EventoId == eventoId && ce.CategoriaId == categoriaId))
                throw new InvalidOperationException(
                    $"Categoria {categoriaId} não está vinculada ao evento {eventoId}.");

            if (await _context.ChavesKata.AnyAsync(k =>
                    k.EventoId == eventoId && k.CategoriaId == categoriaId))
                throw new InvalidOperationException(
                    "A chave de kata desta categoria já foi gerada.");

            var inscritos = await _context.Inscricoes
                .Where(i => i.EventoId == eventoId && i.CategoriaId == categoriaId)
                .OrderBy(i => i.Id)
                .Select(i => i.Id)
                .ToListAsync();

            if (inscritos.Count < 2)
                throw new InvalidOperationException(
                    $"A categoria {categoriaId} tem {inscritos.Count} atleta(s). " +
                    "Mínimo de 2.");

            var tamanho = Chaveamento.ProximoPotenciaDe2(inscritos.Count);

            var slots = Chaveamento.Distribuir(inscritos.Count)
                .Select(i => i < 0 ? (int?)null : inscritos[i])
                .ToArray();

            var chave = new ChaveKata
            {
                EventoId = eventoId,
                CategoriaId = categoriaId,
                GeradaEm = DateTime.Now
            };

            var lutas = new List<LutaKata>();

            for (var o = 0; o < tamanho / 2; o++)
                lutas.Add(new LutaKata
                {
                    Rodada = 1,
                    Ordem = o,
                    InscricaoAId = slots[o * 2],
                    InscricaoBId = slots[o * 2 + 1]
                });

            var rodada = 1;
            var qtd = tamanho / 2;
            while (qtd > 1)
            {
                rodada++;
                qtd /= 2;
                for (var o = 0; o < qtd; o++)
                    lutas.Add(new LutaKata { Rodada = rodada, Ordem = o });
            }

            foreach (var l in lutas.Where(x => x.Rodada == 1))
            {
                if (l.InscricaoAId is not null && l.InscricaoBId is null)
                {
                    l.VencedorLado = "A";
                    l.Status = StatusLuta.Concluida;
                }
                else if (l.InscricaoBId is not null && l.InscricaoAId is null)
                {
                    l.VencedorLado = "B";
                    l.Status = StatusLuta.Concluida;
                }
                else
                {
                    l.Status = StatusLuta.Pronta;
                }
            }

            Propagar(lutas);

            chave.Lutas = lutas;
            await _context.ChavesKata.AddAsync(chave);
            await _context.SaveChangesAsync();

            return new ChaveGeradaDto
            {
                Mensagem = "Chave de kata gerada.",
                Id = chave.Id,
                Lutas = lutas.Count
            };
        }

        public async Task<ResultadoRegistradoDto> RegistrarResultado(
            int lutaId, ResultadoKataDto dto)
        {
            var luta = await _context.LutasKata
                .Include(l => l.Apresentacoes).ThenInclude(a => a.Notas)
                .FirstOrDefaultAsync(l => l.Id == lutaId)
                ?? throw new KeyNotFoundException($"Confronto {lutaId} não encontrado.");

            if (luta.Status == StatusLuta.Aguardando)
                throw new InvalidOperationException(
                    "O confronto ainda não tem os dois atletas definidos.");

            if (luta.Status == StatusLuta.Concluida)
                throw new InvalidOperationException("O confronto já foi concluído.");

            var n = dto.NotasA.Length;
            if (n != dto.NotasB.Length || (n != 5 && n != 7))
                throw new InvalidOperationException(
                    "Informe as notas de 5 ou 7 juízes, no mesmo número " +
                    "para os dois atletas.");

            ValidarNotas(dto.NotasA);
            ValidarNotas(dto.NotasB);

            if (string.IsNullOrWhiteSpace(dto.KataA) ||
                string.IsNullOrWhiteSpace(dto.KataB))
                throw new InvalidOperationException("Informe o kata dos dois atletas.");

            var vencedor = CalcularVencedor(dto.NotasA, dto.NotasB)
                ?? throw new InvalidOperationException(
                    "Empate na votação dos juízes. Use painel ímpar (5 ou 7) " +
                    "e sem votos empatados.");

            await ValidarKatas(luta, dto);

            luta.Apresentacoes.Add(new ApresentacaoKata
            {
                InscricaoId = luta.InscricaoAId!.Value,
                Kata = dto.KataA.Trim(),
                Notas = dto.NotasA
                    .Select((x, i) => new NotaKata { Juiz = i + 1, Nota = x })
                    .ToList()
            });

            luta.Apresentacoes.Add(new ApresentacaoKata
            {
                InscricaoId = luta.InscricaoBId!.Value,
                Kata = dto.KataB.Trim(),
                Notas = dto.NotasB
                    .Select((x, i) => new NotaKata { Juiz = i + 1, Nota = x })
                    .ToList()
            });

            luta.VencedorLado = vencedor;
            luta.Status = StatusLuta.Concluida;

            var chave = await _context.LutasKata
                .Where(l => l.ChaveKataId == luta.ChaveKataId)
                .ToListAsync();

            var alvo = chave.FirstOrDefault(l =>
                l.Rodada == luta.Rodada + 1 && l.Ordem == luta.Ordem / 2);

            if (alvo is not null)
            {
                var v = vencedor == "A" ? luta.InscricaoAId : luta.InscricaoBId;

                if (luta.Ordem % 2 == 0) alvo.InscricaoAId = v;
                else                     alvo.InscricaoBId = v;

                if (alvo.InscricaoAId is not null && alvo.InscricaoBId is not null)
                    alvo.Status = StatusLuta.Pronta;
            }

            await _context.SaveChangesAsync();

            var votosA = dto.NotasA.Zip(dto.NotasB).Count(p => p.First > p.Second);
            var votosB = dto.NotasA.Zip(dto.NotasB).Count(p => p.Second > p.First);

            return new ResultadoRegistradoDto
            {
                Mensagem = "Resultado registrado.",
                LutaId = luta.Id,
                VencedorLado = vencedor,
                VotosA = votosA,
                VotosB = votosB,
                MediaA = Math.Round(dto.NotasA.Average(), 2),
                MediaB = Math.Round(dto.NotasB.Average(), 2)
            };
        }

        public async Task<KataChaveDto> Obter(int eventoId, int categoriaId)
        {
            var c = await _context.ChavesKata.AsNoTracking()
                .Include(x => x.Categoria)
                .Include(x => x.Lutas).ThenInclude(l => l.InscricaoA)
                    .ThenInclude(i => i!.EventoKohai.Kohai)
                .Include(x => x.Lutas).ThenInclude(l => l.InscricaoB)
                    .ThenInclude(i => i!.EventoKohai.Kohai)
                .Include(x => x.Lutas).ThenInclude(l => l.Apresentacoes)
                    .ThenInclude(a => a.Notas)
                .FirstOrDefaultAsync(x =>
                    x.EventoId == eventoId && x.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException(
                    "Chave de kata não gerada para esta categoria.");

            var total = c.Lutas.Max(l => l.Rodada);

            return new KataChaveDto
            {
                Id = c.Id,
                EventoId = c.EventoId,
                CategoriaId = c.CategoriaId,
                Categoria = c.Categoria.Nome,
                GeradaEm = c.GeradaEm,

                Rodadas = c.Lutas
                    .GroupBy(l => l.Rodada)
                    .OrderBy(g => g.Key)
                    .Select(g => new KataRodadaDto
                    {
                        Rodada = g.Key,
                        Nome = Chaveamento.NomeRodada(g.Key, total),
                        Lutas = g.OrderBy(l => l.Ordem).Select(l => new LutaKataDto
                        {
                            Id = l.Id,
                            Ordem = l.Ordem,
                            AtletaA = l.InscricaoA?.EventoKohai.Kohai.Nome ?? "—",
                            AtletaB = l.InscricaoB?.EventoKohai.Kohai.Nome ?? "—",
                            VencedorLado = l.VencedorLado,
                            Status = l.Status.ToString(),
                            EhBye = l.EhBye,
                            Apresentacoes = l.Apresentacoes.Select(a => new ApresentacaoKataDto
                            {
                                InscricaoId = a.InscricaoId,
                                Kata = a.Kata,
                                Notas = a.Notas.OrderBy(x => x.Juiz)
                                    .Select(x => x.Nota).ToArray(),
                                Media = a.Notas.Any()
                                    ? Math.Round(a.Notas.Average(x => x.Nota), 2)
                                    : 0m
                            }).ToList()
                        }).ToList()
                    }).ToList()
            };
        }

        public async Task Excluir(int eventoId, int categoriaId)
        {
            var c = await _context.ChavesKata
                .FirstOrDefaultAsync(x =>
                    x.EventoId == eventoId && x.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException("Chave não encontrada.");

            _context.ChavesKata.Remove(c);
            await _context.SaveChangesAsync();
        }

        public static string? CalcularVencedor(decimal[] a, decimal[] b)
        {
            if (a.All(n => n == 0)) return "B";
            if (b.All(n => n == 0)) return "A";

            int va = 0, vb = 0;
            for (var i = 0; i < a.Length; i++)
            {
                if (a[i] > b[i]) va++;
                else if (b[i] > a[i]) vb++;
                else return null;   // voto empatado: painel inválido
            }

            if (va == vb) return null;
            return va > vb ? "A" : "B";
        }

        private static void ValidarNotas(decimal[] notas)
        {
            foreach (var n in notas)
                if (n != 0m && (n < 5m || n > 10m))
                    throw new InvalidOperationException(
                        $"Nota {n} inválida. Use 5,0 a 10,0 " +
                        "(0,0 = desclassificação).");

            if (notas.Any(n => (n * 10) % 1 != 0))
                throw new InvalidOperationException(
                    "As notas devem ter no máximo uma casa decimal.");
        }

        private async Task ValidarKatas(LutaKata luta, ResultadoKataDto dto)
        {
            if (string.Equals(dto.KataA.Trim(), dto.KataB.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Os dois atletas não podem apresentar o mesmo kata " +
                    "no mesmo confronto.");

            var pares = new[]
            {
                (luta.InscricaoAId!.Value, dto.KataA.Trim()),
                (luta.InscricaoBId!.Value, dto.KataB.Trim())
            };

            foreach (var (inscricaoId, kata) in pares)
            {
                var anteriores = await _context.ApresentacoesKata
                    .Where(x => x.InscricaoId == inscricaoId
                             && x.LutaKata.ChaveKataId == luta.ChaveKataId)
                    .Select(x => x.Kata)
                    .ToListAsync();

                if (anteriores.Any(k =>
                        k.Equals(kata, StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException(
                        $"A inscrição {inscricaoId} já apresentou '{kata}' nesta " +
                        "chave. É preciso um kata diferente a cada rodada.");

                if (anteriores.Count >= 5)
                    throw new InvalidOperationException(
                        "Limite de 5 katas diferentes por competição.");
            }
        }

        private static void Propagar(List<LutaKata> lutas) => Chaveamento.Propagar(
            lutas,
            l => l.Rodada, l => l.Ordem, l => l.Status, l => l.VencedorLado,
            l => l.InscricaoAId, (l, v) => l.InscricaoAId = v,
            l => l.InscricaoBId, (l, v) => l.InscricaoBId = v,
            (l, s) => l.Status = s);
    }
}
