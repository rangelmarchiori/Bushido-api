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
	    var nomeSexo = data.SexoBiologico?.Trim() ?? string.Empty;

	    var sexo = await _context.Sexos
		.FirstOrDefaultAsync(s => s.Nome == nomeSexo)
		?? throw new InvalidOperationException(
		    $"Sexo biológico '{data.SexoBiologico}' inválido. Use 'Masculino' ou 'Feminino'.");

	    var kohai = _mapper.Map<Kohai>(data);

	    kohai.SexoId = sexo.Id;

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

	    if (!forcar)
	    {
		var erros = new List<string>();
		var idade = CalcularIdade(kohai.DataNascimento);

		if (categoria.Idade != idade)
		    erros.Add($"idade (atleta {idade}, categoria {categoria.Idade})");

		if (categoria.Faixa != kohai.Faixa)
		    erros.Add($"faixa (atleta {kohai.Faixa}, categoria {categoria.Faixa})");

		if (kohai.Peso < categoria.PesoMin || kohai.Peso > categoria.PesoMax)
		    erros.Add($"peso (atleta {kohai.Peso} kg, categoria {categoria.PesoMin}–{categoria.PesoMax} kg)");

		if (!string.IsNullOrEmpty(categoria.SexoBiologico)
		    && categoria.SexoBiologico != "Unissex"
		    && categoria.SexoBiologico != kohai.SexoBiologico)
		    erros.Add($"sexo (atleta {kohai.SexoBiologico}, categoria {categoria.SexoBiologico})");

		if (erros.Count > 0)
		    throw new InvalidOperationException(
			$"Categoria incompatível — divergência em: {string.Join("; ", erros)}");
	    }

	    kohai.CategoriaId = categoriaId;
	    var eventosInscritos = await _context.EventoKohais
		.Where(ek => ek.KohaiId == kohaiId)
		.Select(ek => new { ek.EventoId, ek.CategoriaId })
		.ToListAsync();

	    if (eventosInscritos.Count > 0)
	    {

		if (eventosInscritos.Any(e => e.CategoriaId != categoriaId))
		{
		    var nomes = await _context.Eventos
			.Where(e => eventosInscritos.Select(x => x.EventoId).Contains(e.Id))
			.Select(e => e.Nome)
			.ToListAsync();

		    throw new InvalidOperationException(
			$"Atleta {kohai.Nome} já está inscrito em: {string.Join(", ", nomes)}. " +
			"Cancele a inscrição antes de trocar de categoria.");
		}
	    }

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
