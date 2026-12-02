using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class KataService(BushidoDbContext context, IMapper mapper)
    {
        private readonly BushidoDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<KataResponseDto>> FindAll()
            => await _context.Katas
                .ProjectTo<KataResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<KataResponseDto?> FindById(int id)
            => await _context.Katas
                .ProjectTo<KataResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

        // ---------- etapa 1: cadastra a folha ----------
        public async Task<Kata> Create(KataDto data)
        {
            _ = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == data.EventoId)
                ?? throw new KeyNotFoundException($"Evento {data.EventoId} não encontrado");

            _ = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == data.CategoriaId)
                ?? throw new KeyNotFoundException($"Categoria {data.CategoriaId} não encontrada");

            var jaExiste = await _context.Katas
                .AnyAsync(x => x.EventoId == data.EventoId && x.CategoriaId == data.CategoriaId);

            if (jaExiste)
                throw new InvalidOperationException(
                    "Já existe uma folha de kata para esta categoria neste evento");

            var kata = _mapper.Map<Kata>(data);
            await _context.Katas.AddAsync(kata);
            await _context.SaveChangesAsync();
            return kata;
        }

        // ---------- etapa 2: gera a chave ----------
        public async Task<Kata> GerarChave(int eventoId, int categoriaId, string chave)
        {
            if (string.IsNullOrWhiteSpace(chave))
                throw new InvalidOperationException("Informe a chave (katas sorteados)");

            var kata = await _context.Katas
                .FirstOrDefaultAsync(x => x.EventoId == eventoId && x.CategoriaId == categoriaId)
                ?? throw new KeyNotFoundException(
                    "Cadastre a folha de kata para esta categoria neste evento antes de gerar a chave");

            if (!string.IsNullOrWhiteSpace(kata.Chave))
                throw new InvalidOperationException("Chave já gerada; exclua antes de gerar novamente");

            var inscritos = await _context.EventoKohais
                .CountAsync(x => x.EventoId == eventoId && x.Kohai.CategoriaId == categoriaId);

            if (inscritos < 2)
                throw new InvalidOperationException(
                    $"São necessários ao menos 2 atletas na categoria; há {inscritos}");

            kata.Chave = chave.Trim();
            _context.Katas.Update(kata);
            await _context.SaveChangesAsync();
            return kata;
        }

        public async Task<Kata> Update(int id, KataUpdateDto data)
        {
            var kata = await _context.Katas.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kata {id} não encontrado");

            // não deixa trocar a categoria de uma chave já gerada
            if (!string.IsNullOrWhiteSpace(kata.Chave) &&
                (data.EventoId != kata.EventoId || data.CategoriaId != kata.CategoriaId))
                throw new InvalidOperationException(
                    "Não é possível alterar evento/categoria de uma chave já gerada");

            _mapper.Map(data, kata);
            _context.Katas.Update(kata);
            await _context.SaveChangesAsync();
            return kata;
        }

        public async Task Delete(int id)
        {
            var kata = await _context.Katas.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kata {id} não encontrado");

            _context.Katas.Remove(kata);
            await _context.SaveChangesAsync();
        }

        public async Task LimparChave(int id)
        {
            var kata = await _context.Katas.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kata {id} não encontrado");

            if (string.IsNullOrWhiteSpace(kata.Chave))
                throw new InvalidOperationException("Esta folha ainda não tem chave gerada");

            kata.Chave = null;
            _context.Katas.Update(kata);
            await _context.SaveChangesAsync();
        }
    }
}
