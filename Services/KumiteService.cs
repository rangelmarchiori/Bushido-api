using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Bushido.Lib;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class KumiteService
    {
        private readonly BushidoDbContext _context;

        public KumiteService(BushidoDbContext context) => _context = context;

        public async Task<ChaveGeradaDto> GerarChave(int eventoId, int categoriaId)
        {
            if (!await _context.CategoriaEventos.AnyAsync(ce =>
                    ce.EventoId == eventoId && ce.CategoriaId == categoriaId))
                throw new InvalidOperationException(
                    $"Categoria {categoriaId} não está vinculada ao evento {eventoId}.");

            if (await _context.Kumites.AnyAsync(k =>
                    k.EventoId == eventoId && k.CategoriaId == categoriaId))
                throw new InvalidOperationException(
                    $"A chave de kumite da categoria {categoriaId} no evento " +
                    $"{eventoId} já foi gerada.");

            var inscritos = await _context.Inscricoes
                .Where(i => i.EventoId == eventoId && i.CategoriaId == categoriaId)
                .OrderBy(i => i.Id)
                .Select(i => i.Id)
                .ToListAsync();

            if (inscritos.Count < 2)
                throw new InvalidOperationException(
                    $"A categoria {categoriaId} tem {inscritos.Count} atleta(s) " +
                    "inscrito(s). Só é possível gerar chave com 2 ou mais.");

            var tamanho = Chaveamento.ProximoPotenciaDe2(inscritos.Count);

            var slots = Chaveamento.Distribuir(inscritos.Count)
                .Select(i => i < 0 ? (int?)null : inscritos[i])
                .ToArray();

            var kumite = new Kumite
            {
                EventoId = eventoId,
                CategoriaId = categoriaId,
                GeradaEm = DateTime.Now
            };

            var lutas = new List<LutaKumite>();

            for (var o = 0; o < tamanho / 2; o++)
                lutas.Add(new LutaKumite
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
                    lutas.Add(new LutaKumite { Rodada = rodada, Ordem = o });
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

            kumite.Lutas = lutas;
            await _context.Kumites.AddAsync(kumite);
            await _context.SaveChangesAsync();

            return new ChaveGeradaDto
            {
                Mensagem = "Chave de kumite gerada.",
                Id = kumite.Id,
                Lutas = lutas.Count
            };
        }

        public async Task<ResultadoRegistradoDto> RegistrarResultado(
            int lutaId, string vencedorLado, int? placarA, int? placarB)
        {
            var luta = await _context.LutasKumite
                .FirstOrDefaultAsync(l => l.Id == lutaId)
                ?? throw new KeyNotFoundException($"Luta {lutaId} não encontrada.");

            if (luta.Status == StatusLuta.Aguardando)
                throw new InvalidOperationException(
                    "A luta ainda não tem os dois atletas definidos.");

            if (luta.Status == StatusLuta.Concluida)
                throw new InvalidOperationException("A luta já foi concluída.");

            var lado = (vencedorLado ?? string.Empty).Trim().ToUpperInvariant();
            if (lado != "A" && lado != "B")
                throw new InvalidOperationException("Vencedor deve ser 'A' ou 'B'.");

            luta.VencedorLado = lado;
            luta.PlacarA = placarA;
            luta.PlacarB = placarB;
            luta.Status = StatusLuta.Concluida;

            var chave = await _context.LutasKumite
                .Where(l => l.KumiteId == luta.KumiteId)
                .ToListAsync();

            var alvo = chave.FirstOrDefault(l =>
                l.Rodada == luta.Rodada + 1 && l.Ordem == luta.Ordem / 2);

            if (alvo is not null)
            {
                if (alvo.Status == StatusLuta.Concluida)
                    throw new InvalidOperationException(
                        "A luta da rodada seguinte já foi concluída. Refaça a chave.");

                var v = lado == "A" ? luta.InscricaoAId : luta.InscricaoBId;

                if (luta.Ordem % 2 == 0) alvo.InscricaoAId = v;
                else                     alvo.InscricaoBId = v;

                if (alvo.InscricaoAId is not null && alvo.InscricaoBId is not null)
                    alvo.Status = StatusLuta.Pronta;
            }

            await _context.SaveChangesAsync();

            return new ResultadoRegistradoDto
            {
                Mensagem = "Resultado registrado.",
                LutaId = luta.Id,
                VencedorLado = lado,
                PlacarA = placarA,
                PlacarB = placarB
            };
        }

        public async Task<KumiteChaveDto> Obter(int eventoId, int categoriaId)
        {
            var k = await _context.Kumites.AsNoTracking()
                .Include(x => x.Categoria)
                .Include(x => x.Lutas).ThenInclude(l => l.InscricaoA)
                    .ThenInclude(i => i!.EventoKohai.Kohai)
                .Include(x => x.Lutas).ThenInclude(l => l.InscricaoB)
                    .ThenInclude(i => i!.EventoKohai.Kohai)
                .FirstOrDefaultAsync(x =>
                    x.EventoId == eventoId && x.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException(
                    "Chave de kumite não gerada para esta categoria.");

            var total = k.Lutas.Max(l => l.Rodada);

            return new KumiteChaveDto
            {
                Id = k.Id,
                EventoId = k.EventoId,
                CategoriaId = k.CategoriaId,
                Categoria = k.Categoria.Nome,
                GeradaEm = k.GeradaEm,

                Rodadas = k.Lutas
                    .GroupBy(l => l.Rodada)
                    .OrderBy(g => g.Key)
                    .Select(g => new KumiteRodadaDto
                    {
                        Rodada = g.Key,
                        Nome = Chaveamento.NomeRodada(g.Key, total),
                        Lutas = g.OrderBy(l => l.Ordem).Select(l => new LutaKumiteDto
                        {
                            Id = l.Id,
                            Ordem = l.Ordem,
                            AtletaA = l.InscricaoA is null
                                ? "—" : l.InscricaoA.EventoKohai.Kohai.Nome,
                            AtletaB = l.InscricaoB is null
                                ? "—" : l.InscricaoB.EventoKohai.Kohai.Nome,
                            VencedorLado = l.VencedorLado,
                            PlacarA = l.PlacarA,
                            PlacarB = l.PlacarB,
                            Status = l.Status.ToString(),
                            EhBye = l.EhBye
                        }).ToList()
                    }).ToList()
            };
        }

        public async Task Excluir(int eventoId, int categoriaId)
        {
            var k = await _context.Kumites
                .FirstOrDefaultAsync(x =>
                    x.EventoId == eventoId && x.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException("Chave não encontrada.");

            _context.Kumites.Remove(k);   
            await _context.SaveChangesAsync();
        }

        private static void Propagar(List<LutaKumite> lutas) => Chaveamento.Propagar(
            lutas,
            l => l.Rodada, l => l.Ordem, l => l.Status, l => l.VencedorLado,
            l => l.InscricaoAId, (l, v) => l.InscricaoAId = v,
            l => l.InscricaoBId, (l, v) => l.InscricaoBId = v,
            (l, s) => l.Status = s);
    }
}
