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

	public async Task<List<KohaiResponseDto>> GetAll()
        {
            var lista = await _context.Kohais.AsNoTracking()
                .Include(k => k.Sexo)
                .OrderBy(k => k.Nome)
                .ToListAsync();

            return _mapper.Map<List<KohaiResponseDto>>(lista);
        }

        public async Task<KohaiResponseDto> GetById(int id)
        {
            var k = await _context.Kohais.AsNoTracking()
                .Include(x => x.Sexo)
                .FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kohai {id} não encontrado.");

            return _mapper.Map<KohaiResponseDto>(k);
        }

        public async Task<KohaiResponseDto> Create(KohaiDto data)
        {
            var sexo = await ResolverSexo(data.SexoBiologico);

            var kohai = _mapper.Map<Kohai>(data);
            kohai.SexoId = sexo.Id;

            await _context.Kohais.AddAsync(kohai);
            await _context.SaveChangesAsync();

            kohai.Sexo = sexo;
            return _mapper.Map<KohaiResponseDto>(kohai);
        }

        public async Task<KohaiResponseDto> Update(int id, KohaiDto data)
        {
            var kohai = await _context.Kohais
                .FirstOrDefaultAsync(k => k.Id == id)
                ?? throw new KeyNotFoundException($"Kohai {id} não encontrado.");

            var sexo = await ResolverSexo(data.SexoBiologico);

            _mapper.Map(data, kohai);
            kohai.SexoId = sexo.Id;

            await _context.SaveChangesAsync();

            kohai.Sexo = sexo;
            return _mapper.Map<KohaiResponseDto>(kohai);
        }

        public async Task Delete(int id)
        {
            var kohai = await _context.Kohais
                .FirstOrDefaultAsync(k => k.Id == id)
                ?? throw new KeyNotFoundException($"Kohai {id} não encontrado.");

            _context.Kohais.Remove(kohai);
            await _context.SaveChangesAsync();
        }

        private async Task<Sexo> ResolverSexo(string? nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new InvalidOperationException(
                    "Informe o sexo biológico ('Masculino' ou 'Feminino').");

            var limpo = nome.Trim();

            return await _context.Sexos.FirstOrDefaultAsync(s => s.Nome == limpo)
                ?? throw new InvalidOperationException(
                    $"Sexo biológico '{limpo}' inválido. Use 'Masculino' ou 'Feminino'.");
        }
      
    }
}
