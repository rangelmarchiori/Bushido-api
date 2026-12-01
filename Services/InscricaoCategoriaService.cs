using AutoMapper;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Bushido.Lib;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class InscricaoCategoriaService
    {
        private readonly BushidoDbContext _context;
        private readonly IMapper _mapper;

        public InscricaoCategoriaService(BushidoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<EventoKohaiResponseDto> InscreverNoEvento(
            int eventoId, int kohaiId)
        {
            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == eventoId)
                ?? throw new KeyNotFoundException($"Evento {eventoId} não encontrado.");

            var kohai = await _context.Kohais
                .FirstOrDefaultAsync(k => k.Id == kohaiId)
                ?? throw new KeyNotFoundException($"Kohai {kohaiId} não encontrado.");

            if (await _context.EventoKohais.AnyAsync(x =>
                    x.EventoId == eventoId && x.KohaiId == kohaiId))
                throw new InvalidOperationException(
                    $"Atleta {kohai.Nome} já está inscrito no evento {evento.Nome}.");

            var ek = new EventoKohai
            {
                EventoId = eventoId,
                KohaiId = kohaiId,
                Identificacao = $"INSC-{eventoId:D3}-{kohaiId:D3}",
                Status = true
            };

            await _context.EventoKohais.AddAsync(ek);
            await _context.SaveChangesAsync();

            return new EventoKohaiResponseDto
            {
                KohaiId = kohaiId,
                Identificacao = ek.Identificacao,
                Status = ek.Status,
                Nome = kohai.Nome,
                Dojo = kohai.Dojo,
                Categorias = new List<InscricaoResumoDto>()
            };
        }

        public async Task CancelarInscricaoNoEvento(int eventoId, int kohaiId)
        {
            var ek = await _context.EventoKohais.Include(x => x.Inscricoes)
                .FirstOrDefaultAsync(x => x.EventoId == eventoId && x.KohaiId == kohaiId)
                ?? throw new KeyNotFoundException(
                    $"Atleta {kohaiId} não está inscrito no evento {eventoId}.");

            if (ek.Inscricoes.Any())
                throw new InvalidOperationException(
                    $"Atleta {kohaiId} está inscrito em {ek.Inscricoes.Count} " +
                    "categoria(s) deste evento. Remova das categorias primeiro.");

            _context.EventoKohais.Remove(ek);
            await _context.SaveChangesAsync();
        }

     
        public async Task<InscricaoResponseDto> InscreverNaCategoria(
            int eventoId, int kohaiId, int categoriaId, bool forcar = false)
        {
     
            _ = await _context.EventoKohais
                    .FirstOrDefaultAsync(x => x.EventoId == eventoId && x.KohaiId == kohaiId)
                ?? throw new InvalidOperationException(
                    $"Atleta {kohaiId} não está inscrito no evento {eventoId}. " +
                    $"Inscreva primeiro em POST /eventos/{eventoId}/kohais/{kohaiId}.");

            var kohai = await _context.Kohais.Include(k => k.Sexo)
                .FirstAsync(k => k.Id == kohaiId);


            var vinculo = await _context.CategoriaEventos
                .Include(ce => ce.Categoria).ThenInclude(c => c.Sexo)
                .FirstOrDefaultAsync(ce =>
                    ce.EventoId == eventoId && ce.CategoriaId == categoriaId)
                ?? throw new InvalidOperationException(
                    $"A categoria {categoriaId} não está vinculada ao evento {eventoId}. " +
                    $"Disponíveis: {await NomesDisponiveis(eventoId)}.");

            var categoria = vinculo.Categoria;

            if (categoria.SexoId != kohai.SexoId)
                throw new InvalidOperationException(
                    $"Atleta {kohai.Nome} ({kohai.Sexo.Nome}) não pode entrar na " +
                    $"categoria {categoria.Nome}, que é {categoria.Sexo.Nome}.");

            if (!forcar)
            {
                var erros = new List<string>();
                var idade = Idade.Calcular(kohai.DataNascimento.ToDateTime(TimeOnly.MinValue));


                if (categoria.Idade != idade)
                    erros.Add($"idade (atleta {idade}, categoria {categoria.Idade})");

                if (!string.Equals(categoria.Faixa, kohai.Faixa,
                        StringComparison.OrdinalIgnoreCase))
                    erros.Add($"faixa (atleta {kohai.Faixa}, categoria {categoria.Faixa})");

                if (kohai.Peso < categoria.PesoMin || kohai.Peso > categoria.PesoMax)
                    erros.Add($"peso (atleta {kohai.Peso} kg, " +
                              $"categoria {categoria.PesoMin}–{categoria.PesoMax} kg)");

                if (erros.Count > 0)
                    throw new InvalidOperationException(
                        $"Categoria {categoria.Nome} incompatível — divergência em: " +
                        $"{string.Join("; ", erros)}.");
            }

            if (await _context.Inscricoes.AnyAsync(i =>
                    i.EventoId == eventoId && i.KohaiId == kohaiId
                    && i.CategoriaId == categoriaId))
                throw new InvalidOperationException(
                    $"Atleta {kohai.Nome} já está inscrito na categoria {categoria.Nome}.");

            if (await ChaveGerada(eventoId, categoriaId))
                throw new InvalidOperationException(
                    $"A chave da categoria {categoria.Nome} já foi gerada. " +
                    "Exclua a chave antes de incluir atletas.");

            var insc = new InscricaoCategoria
            {
                EventoId = eventoId,
                KohaiId = kohaiId,
                CategoriaId = categoriaId
            };

            await _context.Inscricoes.AddAsync(insc);
            await _context.SaveChangesAsync();

            var salva = await _context.Inscricoes.AsNoTracking()
                .Include(i => i.CategoriaEvento).ThenInclude(ce => ce.Categoria)
	        .Include(i => i.EventoKohai).ThenInclude(ek => ek.Kohai) 
                .FirstAsync(i => i.Id == insc.Id);

            return _mapper.Map<InscricaoResponseDto>(salva);
        }

        public async Task RemoverDaCategoria(int eventoId, int kohaiId, int categoriaId)
        {
            var insc = await _context.Inscricoes.FirstOrDefaultAsync(i =>
                    i.EventoId == eventoId && i.KohaiId == kohaiId
                    && i.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException(
                    $"Atleta {kohaiId} não está inscrito na categoria {categoriaId} " +
                    $"do evento {eventoId}.");

            if (await ChaveGerada(eventoId, categoriaId))
                throw new InvalidOperationException(
                    "A chave desta categoria já foi gerada. " +
                    "Exclua a chave antes de remover atletas.");

            _context.Inscricoes.Remove(insc);
            await _context.SaveChangesAsync();
        }

        public async Task<List<InscricaoResponseDto>> ListarCategoriasDoAtleta(
            int eventoId, int kohaiId)
        {
            if (!await _context.EventoKohais.AnyAsync(x =>
                    x.EventoId == eventoId && x.KohaiId == kohaiId))
                throw new InvalidOperationException(
                    $"Atleta {kohaiId} não está inscrito no evento {eventoId}.");

            var lista = await _context.Inscricoes.AsNoTracking()
		.Where(i => i.EventoId == eventoId && i.KohaiId == kohaiId)
		.Include(i => i.CategoriaEvento).ThenInclude(ce => ce.Categoria)
	        .Include(i => i.EventoKohai).ThenInclude(ek => ek.Kohai)
		.OrderBy(i => i.CategoriaEvento.Categoria.Nome)
		.ToListAsync();


            return _mapper.Map<List<InscricaoResponseDto>>(lista);
        }
        private async Task<bool> ChaveGerada(int eventoId, int categoriaId)
            => await _context.Kumites.AnyAsync(k =>
                   k.EventoId == eventoId && k.CategoriaId == categoriaId)
            || await _context.ChavesKata.AnyAsync(k =>
                   k.EventoId == eventoId && k.CategoriaId == categoriaId);

        private async Task<string> NomesDisponiveis(int eventoId)
        {
            var lista = await _context.CategoriaEventos.AsNoTracking()
                .Where(ce => ce.EventoId == eventoId)
                .Select(ce => $"{ce.CategoriaId}-{ce.Categoria.Nome}")
                .ToListAsync();

            return lista.Count == 0
                ? "nenhuma (vincule em POST /eventos/{id}/categorias/{categoriaId})"
                : string.Join(", ", lista);
        }
    }
}
