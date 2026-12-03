using AutoMapper;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class CategoriaService
    {
        private readonly BushidoDbContext _context;
        private readonly IMapper _mapper;

        public CategoriaService(BushidoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<CategoriaResponseDto>> GetAll()
        {
            var lista = await _context.Categorias.AsNoTracking()
                .Include(c => c.Sexo)
                .OrderBy(c => c.Idade).ThenBy(c => c.SexoId).ThenBy(c => c.PesoMin)
                .ToListAsync();

            return _mapper.Map<List<CategoriaResponseDto>>(lista);
        }

        public async Task<CategoriaResponseDto> GetById(int id)
        {
            var cat = await _context.Categorias.AsNoTracking()
                .Include(c => c.Sexo)
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new KeyNotFoundException($"Categoria {id} não encontrada.");

            return _mapper.Map<CategoriaResponseDto>(cat);
        }

        public async Task<CategoriaResponseDto> Create(CategoriaCreateDto dto)
        {
            if (dto.PesoMax < dto.PesoMin)
                throw new InvalidOperationException(
                    "Peso máximo não pode ser menor que o mínimo.");

            if (!await _context.Sexos.AnyAsync(s => s.Id == dto.SexoId))
                throw new InvalidOperationException($"Sexo {dto.SexoId} não existe.");

            var duplicada = await _context.Categorias.AnyAsync(c =>
                c.Idade == dto.Idade && c.Faixa == dto.Faixa && c.SexoId == dto.SexoId
                && c.PesoMin == dto.PesoMin && c.PesoMax == dto.PesoMax);

            if (duplicada)
                throw new InvalidOperationException(
                    "Já existe uma categoria com esses critérios.");

            var cat = _mapper.Map<Categoria>(dto);
            await _context.Categorias.AddAsync(cat);
            await _context.SaveChangesAsync();

            return await GetById(cat.Id);
        }

        public async Task<CategoriaResponseDto> Update(int id, CategoriaUpdateDto dto)
        {
            var cat = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new KeyNotFoundException($"Categoria {id} não encontrada.");

            if (dto.PesoMax < dto.PesoMin)
                throw new InvalidOperationException(
                    "Peso máximo não pode ser menor que o mínimo.");

            if (!await _context.Sexos.AnyAsync(s => s.Id == dto.SexoId))
                throw new InvalidOperationException($"Sexo {dto.SexoId} não existe.");

            _mapper.Map(dto, cat);
            await _context.SaveChangesAsync();

            return await GetById(cat.Id);
        }

        public async Task Delete(int id)
        {
            var cat = await _context.Categorias
                .FirstOrDefaultAsync(c => c.Id == id)
                ?? throw new KeyNotFoundException($"Categoria {id} não encontrada.");

            _context.Categorias.Remove(cat);
            await _context.SaveChangesAsync();
        }
    }
}
