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

	public async Task<Kohai> VincularCategoria(int kohaiId, int categoriaId, bool forcar = false)
	{
	    var kohai = await _context.Kohais.FirstOrDefaultAsync(x => x.Id == kohaiId)
		?? throw new KeyNotFoundException($"Kohai {kohaiId} não encontrado");

	    var categoria = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == categoriaId)
		?? throw new KeyNotFoundException($"Categoria {categoriaId} não encontrada");

	    if (kohai.CategoriaId == categoriaId)
		return kohai;

	    var emLuta = await _context.Kumites.AnyAsync(k =>
							 (k.Kohai1Id == kohaiId || k.Kohai2Id == kohaiId) && k.Status == "Pendente");

	    if (emLuta)
		throw new InvalidOperationException(
		    "Atleta possui luta pendente. Finalize ou exclua a chave antes de trocar de categoria.");

	    if (!forcar)
	    {
		if (!string.Equals(kohai.Faixa?.Trim(), categoria.Faixa?.Trim(),
				   StringComparison.OrdinalIgnoreCase))
		    throw new InvalidOperationException(
			$"Faixa do atleta ({kohai.Faixa}) difere da categoria ({categoria.Faixa}). " +
			"force caso nescessario");

		if (categoria.PesoMin is not null && kohai.Peso < categoria.PesoMin.Value)
		    throw new InvalidOperationException(
			$"Peso {kohai.Peso} kg abaixo do mínimo {categoria.PesoMin} kg da categoria.");

		if (categoria.PesoMax is not null && kohai.Peso > categoria.PesoMax.Value)
		    throw new InvalidOperationException(
			$"Peso {kohai.Peso} kg acima do máximo {categoria.PesoMax} kg da categoria.");
	    }

	    kohai.CategoriaId = categoriaId;
	    _context.Kohais.Update(kohai);
	    await _context.SaveChangesAsync();
	    return kohai;
	}

	public async Task<Kohai> RemoverCategoria(int kohaiId)
	{
	    var kohai = await _context.Kohais.FirstOrDefaultAsync(x => x.Id == kohaiId)
		?? throw new KeyNotFoundException($"Kohai {kohaiId} não encontrado");

	    if (kohai.CategoriaId is null)
		throw new InvalidOperationException("Atleta não possui categoria vinculada");

	    var emLuta = await _context.Kumites.AnyAsync(k =>
							 (k.Kohai1Id == kohaiId || k.Kohai2Id == kohaiId) && k.Status == "Pendente");

	    if (emLuta)
		throw new InvalidOperationException(
		    "Atleta possui luta pendente. Exclua a chave antes de desvincular.");

	    kohai.CategoriaId = null;
	    _context.Kohais.Update(kohai);
	    await _context.SaveChangesAsync();
	    return kohai;
	}

	public async Task<ICollection<KohaiResponseDto>> FindByCategoria(int categoriaId)
	{
	    if (!await _context.Categorias.AnyAsync(x => x.Id == categoriaId))
		throw new KeyNotFoundException($"Categoria {categoriaId} não encontrada");

	    return await _context.Kohais
		.Where(x => x.CategoriaId == categoriaId)
		.OrderBy(x => x.Nome)
		.ProjectTo<KohaiResponseDto>(_mapper.ConfigurationProvider)
		.ToListAsync();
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
