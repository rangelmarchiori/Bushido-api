using Bushido.Data;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class CategoriaEventoService
    {
        private readonly BushidoDbContext _context;

        public CategoriaEventoService(BushidoDbContext context) => _context = context;

        public async Task<List<Categoria>> Listar(int eventoId)
        {
            var existe = await _context.Eventos.AnyAsync(e => e.Id == eventoId);
            if (!existe)
                throw new KeyNotFoundException($"Evento {eventoId} não encontrado.");

            return await _context.CategoriaEventos
                .Where(ce => ce.EventoId == eventoId)
                .Include(ce => ce.Categoria).ThenInclude(c => c.Sexo)
                .Select(ce => ce.Categoria)
                .ToListAsync();
        }

        public async Task<CategoriaEvento> Vincular(int eventoId, int categoriaId)
        {
            _ = await _context.Eventos.FirstOrDefaultAsync(e => e.Id == eventoId)
                ?? throw new KeyNotFoundException($"Evento {eventoId} não encontrado.");

            _ = await _context.Categorias.FirstOrDefaultAsync(c => c.Id == categoriaId)
                ?? throw new KeyNotFoundException($"Categoria {categoriaId} não encontrada.");

            var jaVinculada = await _context.CategoriaEventos
                .AnyAsync(ce => ce.EventoId == eventoId && ce.CategoriaId == categoriaId);

            if (jaVinculada)
                throw new InvalidOperationException(
                    $"Categoria {categoriaId} já está vinculada ao evento {eventoId}.");

            var vinculo = new CategoriaEvento
            {
                EventoId = eventoId,
                CategoriaId = categoriaId
            };

            await _context.CategoriaEventos.AddAsync(vinculo);
            await _context.SaveChangesAsync();
            return vinculo;
        }

        public async Task Remover(int eventoId, int categoriaId)
        {
            var vinculo = await _context.CategoriaEventos
                .FirstOrDefaultAsync(ce => ce.EventoId == eventoId && ce.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException(
                    $"Categoria {categoriaId} não está vinculada ao evento {eventoId}.");


            var inscritos = await _context.EventoKohais
                .CountAsync(ek => ek.EventoId == eventoId && ek.CategoriaId == categoriaId);

            if (inscritos > 0)
                throw new InvalidOperationException(
                    $"Não é possível desvincular a categoria {categoriaId}: " +
                    $"há {inscritos} atleta(s) inscrito(s) nela neste evento.");


            var temChave = await _context.Kumites
                .AnyAsync(k => k.EventoId == eventoId && k.CategoriaId == categoriaId)
                || await _context.Katas
                .AnyAsync(k => k.EventoId == eventoId && k.CategoriaId == categoriaId);

            if (temChave)
                throw new InvalidOperationException(
                    $"Não é possível desvincular a categoria {categoriaId}: " +
                    "a chave já foi gerada. Exclua a chave primeiro.");

            _context.CategoriaEventos.Remove(vinculo);
            await _context.SaveChangesAsync();
        }
    }
}
