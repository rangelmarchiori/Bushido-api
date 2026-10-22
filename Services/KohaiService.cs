using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class KohaiService(BushidoDbContext context, IMapper mapper)
    {
        private readonly BushidoDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<KohaiResponseDto>> FindAll()
            => await _context.Kohais
                .ProjectTo<KohaiResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

        public async Task<KohaiResponseDto?> FindById(int id)
            => await _context.Kohais
                .ProjectTo<KohaiResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Kohai> Create(KohaiDto data)
        {
            var kohai = _mapper.Map<Kohai>(data);

            if (kohai.CategoriaId is null)
                kohai.CategoriaId = await ResolverCategoria(kohai);

            await _context.Kohais.AddAsync(kohai);
            await _context.SaveChangesAsync();
            return kohai;
        }

        public async Task<Kohai> Update(int id, KohaiUpdateDto data)
        {
            var kohai = await _context.Kohais.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new Exception("Kohai não encontrado");

            _mapper.Map(data, kohai);


            kohai.CategoriaId = await ResolverCategoria(kohai);

            _context.Kohais.Update(kohai);
            await _context.SaveChangesAsync();
            return kohai;
        }

        private async Task<int?> ResolverCategoria(Kohai kohai)
        {
            var idade = DateTime.Today.Year - kohai.DataNascimento.Year;

            return await _context.Categorias
                .Where(c => c.Faixa == kohai.Faixa && c.Idade == idade)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();
        }
    }
}
