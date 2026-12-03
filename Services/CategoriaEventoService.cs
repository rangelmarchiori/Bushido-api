using AutoMapper;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class CategoriaEventoService
    {
        private readonly BushidoDbContext _context;
        private readonly IMapper _mapper;

        public CategoriaEventoService(BushidoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CategoriaResponseDto>> Listar(int eventoId)
        {
            if (!await _context.Eventos.AnyAsync(e => e.Id == eventoId))
                throw new KeyNotFoundException($"Evento {eventoId} não encontrado.");

            var lista = await _context.CategoriaEventos.AsNoTracking()
                .Where(ce => ce.EventoId == eventoId)
                .Include(ce => ce.Categoria).ThenInclude(c => c.Sexo)
                .Select(ce => ce.Categoria)
                .OrderBy(c => c.Idade).ThenBy(c => c.SexoId).ThenBy(c => c.PesoMin)
                .ToListAsync();

            return _mapper.Map<List<CategoriaResponseDto>>(lista);
        }

        public async Task<List<AtletaCategoriaDto>> ListarAtletas(
            int eventoId, int categoriaId)
        {
            if (!await _context.CategoriaEventos.AnyAsync(ce =>
                    ce.EventoId == eventoId && ce.CategoriaId == categoriaId))
                throw new KeyNotFoundException(
                    $"Categoria {categoriaId} não está vinculada ao evento {eventoId}.");

            return await _context.Inscricoes.AsNoTracking()
                .Where(i => i.EventoId == eventoId && i.CategoriaId == categoriaId)
                .OrderBy(i => i.EventoKohai.Kohai.Nome)
                .Select(i => new AtletaCategoriaDto
                {
                    Id = i.Id,
                    KohaiId = i.KohaiId,
                    Nome = i.EventoKohai.Kohai.Nome,
                    Faixa = i.EventoKohai.Kohai.Faixa,
                    Peso = i.EventoKohai.Kohai.Peso,
                    Identificacao = i.EventoKohai.Identificacao
                })
                .ToListAsync();
        }

        public async Task Vincular(int eventoId, int categoriaId)
        {
            if (!await _context.Eventos.AnyAsync(e => e.Id == eventoId))
                throw new KeyNotFoundException($"Evento {eventoId} não encontrado.");

            if (!await _context.Categorias.AnyAsync(c => c.Id == categoriaId))
                throw new KeyNotFoundException($"Categoria {categoriaId} não encontrada.");

            if (await _context.CategoriaEventos.AnyAsync(ce =>
                    ce.EventoId == eventoId && ce.CategoriaId == categoriaId))
                throw new InvalidOperationException(
                    $"Categoria {categoriaId} já está vinculada ao evento {eventoId}.");

            await _context.CategoriaEventos.AddAsync(new CategoriaEvento
            {
                EventoId = eventoId,
                CategoriaId = categoriaId
            });
            await _context.SaveChangesAsync();
        }

        public async Task Remover(int eventoId, int categoriaId)
        {
            var vinculo = await _context.CategoriaEventos
                .FirstOrDefaultAsync(ce =>
                    ce.EventoId == eventoId && ce.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException(
                    $"Categoria {categoriaId} não está vinculada ao evento {eventoId}.");

            var inscritos = await _context.Inscricoes
                .CountAsync(i => i.EventoId == eventoId && i.CategoriaId == categoriaId);

            if (inscritos > 0)
                throw new InvalidOperationException(
                    $"Não é possível desvincular: há {inscritos} atleta(s) inscrito(s) " +
                    "nesta categoria.");

            if (await ChaveGerada(eventoId, categoriaId))
                throw new InvalidOperationException(
                    "Não é possível desvincular: a chave já foi gerada. " +
                    "Exclua a chave primeiro.");

            _context.CategoriaEventos.Remove(vinculo);
            await _context.SaveChangesAsync();
        }

        private async Task<bool> ChaveGerada(int eventoId, int categoriaId)
            => await _context.Kumites.AnyAsync(k =>
                   k.EventoId == eventoId && k.CategoriaId == categoriaId)
            || await _context.ChavesKata.AnyAsync(k =>
                   k.EventoId == eventoId && k.CategoriaId == categoriaId);
    }
}
