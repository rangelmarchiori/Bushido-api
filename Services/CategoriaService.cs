using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class CategoriaService(BushidoDbContext context, IMapper mapper)
    {
        private readonly BushidoDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<CategoriaResponseDto>> FindAll()
            => await _context.Categorias
                .ProjectTo<CategoriaResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<CategoriaResponseDto?> FindById(int id)
            => await _context.Categorias
                .ProjectTo<CategoriaResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Categoria> Create(CategoriaDto data)
        {
            await ValidarDuplicidade(data);

            var categoria = _mapper.Map<Categoria>(data);
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task<Categoria> Update(int id, CategoriaUpdateDto data)
        {
            var categoria = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new Exception("Categoria não encontrada");

            await ValidarDuplicidade(data, id);

            _mapper.Map(data, categoria);
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
            return categoria;
        }

        public async Task Delete(int id)
        {
            var categoria = await _context.Categorias
                .Include(x => x.Kohais)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new Exception("Categoria não encontrada");

            if (categoria.Kohais.Count > 0)
                throw new Exception("Não é possível excluir: existem kohais vinculados a esta categoria");

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
        }

        private async Task ValidarDuplicidade(CategoriaDto data, int? idIgnorar = null)
        {
            var existe = await _context.Categorias.AnyAsync(c =>
                c.Faixa == data.Faixa &&
                c.Idade == data.Idade &&
                (idIgnorar == null || c.Id != idIgnorar));

            if (existe)
                throw new Exception($"Já existe categoria de faixa {data.Faixa} com idade {data.Idade}");
        }
    }
}
