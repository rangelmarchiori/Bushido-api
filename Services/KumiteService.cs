using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bushido.Data;
using Bushido.Dtos;
using Bushido.Dtos.Responses;
using Bushido.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bushido.Services
{
    public class KumiteService(BushidoDbContext context, IMapper mapper)
    {
        private readonly BushidoDbContext _context = context;
        private readonly IMapper _mapper = mapper;

    

        public async Task<ICollection<KumiteResponseDto>> FindByEvento(int eventoId)
        {
            if (!await _context.Eventos.AnyAsync(x => x.Id == eventoId))
                throw new KeyNotFoundException($"Evento {eventoId} não encontrado");

            return await _context.Kumites
                .Where(x => x.EventoId == eventoId)
                .OrderBy(x => x.CategoriaId).ThenBy(x => x.Fase).ThenBy(x => x.Posicao)
                .ProjectTo<KumiteResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<ICollection<KumiteResponseDto>> FindByCategoria(int eventoId, int categoriaId)
        {
            if (!await _context.Eventos.AnyAsync(x => x.Id == eventoId))
                throw new KeyNotFoundException($"Evento {eventoId} não encontrado");

            if (!await _context.Categorias.AnyAsync(x => x.Id == categoriaId))
                throw new KeyNotFoundException($"Categoria {categoriaId} não encontrada");

            return await _context.Kumites
                .Where(x => x.EventoId == eventoId && x.CategoriaId == categoriaId)
                .OrderBy(x => x.Fase).ThenBy(x => x.Posicao)
                .ProjectTo<KumiteResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<KumiteResponseDto?> FindById(int id)
            => await _context.Kumites
                .ProjectTo<KumiteResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);


        public async Task<Kumite> Create(KumiteDto data)
        {
            if (string.IsNullOrWhiteSpace(data.Tipo))
                throw new InvalidOperationException("Informe o tipo de luta");

            _ = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == data.EventoId)
                ?? throw new KeyNotFoundException($"Evento {data.EventoId} não encontrado");

            _ = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == data.CategoriaId)
                ?? throw new KeyNotFoundException($"Categoria {data.CategoriaId} não encontrada");

            if (data.Kohai1Id is not null &&
                !await _context.Kohais.AnyAsync(x => x.Id == data.Kohai1Id))
                throw new KeyNotFoundException($"Kohai {data.Kohai1Id} não encontrado");

            if (data.Kohai2Id is not null &&
                !await _context.Kohais.AnyAsync(x => x.Id == data.Kohai2Id))
                throw new KeyNotFoundException($"Kohai {data.Kohai2Id} não encontrado");

            if (data.Kohai1Id is not null && data.Kohai1Id == data.Kohai2Id)
                throw new InvalidOperationException("Os dois atletas da luta não podem ser o mesmo kohai");

            var kumite = _mapper.Map<Kumite>(data);
            kumite.Tipo = data.Tipo.Trim();
            kumite.Status = "Pendente";

            await _context.Kumites.AddAsync(kumite);
            await _context.SaveChangesAsync();
            return kumite;
        }


        public async Task<Kumite> AtualizarTipo(int id, string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                throw new InvalidOperationException("Informe o tipo de luta");

            var kumite = await _context.Kumites.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kumite {id} não encontrado");

            if (kumite.Status == "Finalizada")
                throw new InvalidOperationException(
                    "Não é possível alterar o tipo de uma luta já finalizada");

            kumite.Tipo = tipo.Trim();
            _context.Kumites.Update(kumite);
            await _context.SaveChangesAsync();
            return kumite;
        }



        public async Task<Kumite> RegistrarResultado(int id, int vencedorId)
        {
            var kumite = await _context.Kumites.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kumite {id} não encontrado");

            if (kumite.Kohai1Id is null || kumite.Kohai2Id is null)
                throw new InvalidOperationException("Luta sem dois atletas definidos (bye não recebe resultado)");

            if (kumite.Status == "Finalizada")
                throw new InvalidOperationException("Resultado já registrado para esta luta");

            if (vencedorId != kumite.Kohai1Id && vencedorId != kumite.Kohai2Id)
                throw new InvalidOperationException("Vencedor deve ser um dos dois atletas da luta");

            kumite.VencedorId = vencedorId;
            kumite.Status = "Finalizada";

            _context.Kumites.Update(kumite);
            await _context.SaveChangesAsync();

            await AvancarVencedor(kumite);
            return kumite;
        }

        // ---------- geração da chave ----------

        public async Task<ICollection<Kumite>> GerarChave(int eventoId, int categoriaId, string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                throw new InvalidOperationException("Informe o tipo de luta (ex.: Eliminatória)");

            _ = await _context.Eventos.FirstOrDefaultAsync(x => x.Id == eventoId)
                ?? throw new KeyNotFoundException($"Evento {eventoId} não encontrado");

            _ = await _context.Categorias.FirstOrDefaultAsync(x => x.Id == categoriaId)
                ?? throw new KeyNotFoundException($"Categoria {categoriaId} não encontrada");

            var jaExiste = await _context.Kumites
                .AnyAsync(x => x.EventoId == eventoId && x.CategoriaId == categoriaId);

            if (jaExiste)
                throw new InvalidOperationException(
                    "Já existe chave gerada para esta categoria neste evento. Exclua antes de gerar de novo.");

            var inscritos = await _context.EventoKohais
                .Where(x => x.EventoId == eventoId && x.Kohai.CategoriaId == categoriaId)
                .Select(x => x.KohaiId)
                .ToListAsync();

            if (inscritos.Count < 2)
                throw new InvalidOperationException(
                    $"São necessários ao menos 2 atletas na categoria; há {inscritos.Count}");

            var tipoTratado = tipo.Trim();

   
            var sorteio = inscritos.OrderBy(_ => Guid.NewGuid()).ToList();

	    var slots = 2;
	    while (slots < sorteio.Count) slots *= 2;

	    var vagas = slots - sorteio.Count;   
	    var partidas = slots / 2;            

	    var lutas = new List<Kumite>();
	    var posicao = 1;
	    var indice = 0;

	    for (var i = 0; i < partidas; i++)
	    {
		int? k1, k2;

		if (i < vagas)          
		{
		    k1 = sorteio[indice++];
		    k2 = null;
		}
		else                  
		{
		    k1 = sorteio[indice++];
		    k2 = sorteio[indice++];
		}

		lutas.Add(new Kumite
		{
		    EventoId = eventoId,
		    CategoriaId = categoriaId,
		    Tipo = tipoTratado,
		    Fase = 1,
		    Posicao = posicao++,
		    Kohai1Id = k1,
		    Kohai2Id = k2,
		    Status = "Pendente"
		});
	    }


            foreach (var luta in lutas.Where(l => l.Kohai1Id is null ^ l.Kohai2Id is null))
            {
                luta.VencedorId = luta.Kohai1Id ?? luta.Kohai2Id;
                luta.Status = "Bye";
            }

            await _context.Kumites.AddRangeAsync(lutas);
            await _context.SaveChangesAsync();

            var classificados = lutas
                .Select(l => l.VencedorId)
                .Where(v => v is not null)
                .Select(v => v!.Value)
                .ToList();

            await MontarFasesSeguintes(eventoId, categoriaId, tipoTratado, classificados, 2);

            return await _context.Kumites
                .Where(x => x.EventoId == eventoId && x.CategoriaId == categoriaId)
                .OrderBy(x => x.Fase).ThenBy(x => x.Posicao)
                .ToListAsync();
        }

        private async Task MontarFasesSeguintes(
            int eventoId, int categoriaId, string tipo, List<int> classificados, int fase)
        {
      
            if (classificados.Count < 2) return;

            var proximas = new List<Kumite>();
            var posicao = 1;

            for (var i = 0; i < classificados.Count; i += 2)
            {
                proximas.Add(new Kumite
                {
                    EventoId = eventoId,
                    CategoriaId = categoriaId,
                    Tipo = tipo,
                    Fase = fase,
                    Posicao = posicao++,
                    Kohai1Id = classificados[i],
                    Kohai2Id = i + 1 < classificados.Count ? classificados[i + 1] : null,
                    Status = "Pendente"
                });
            }

         
            foreach (var luta in proximas.Where(l => l.Kohai1Id is null ^ l.Kohai2Id is null))
            {
                luta.VencedorId = luta.Kohai1Id ?? luta.Kohai2Id;
                luta.Status = "Bye";
            }

            await _context.Kumites.AddRangeAsync(proximas);
            await _context.SaveChangesAsync();

            var avancaram = proximas
                .Select(l => l.VencedorId)
                .Where(v => v is not null)
                .Select(v => v!.Value)
                .ToList();

            await MontarFasesSeguintes(eventoId, categoriaId, tipo, avancaram, fase + 1);
        }

        private async Task AvancarVencedor(Kumite kumite)
        {
            if (kumite.VencedorId is null) return;

            var proxima = await _context.Kumites
                .Where(x => x.EventoId == kumite.EventoId
                         && x.CategoriaId == kumite.CategoriaId
                         && x.Fase == kumite.Fase + 1
                         && x.Posicao == (kumite.Posicao + 1) / 2)
                .FirstOrDefaultAsync();

            if (proxima is null) return;  

            if (proxima.Kohai1Id is null) proxima.Kohai1Id = kumite.VencedorId;
            else proxima.Kohai2Id = kumite.VencedorId;

            _context.Kumites.Update(proxima);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteChave(int eventoId, int categoriaId)
        {
            var lutas = await _context.Kumites
                .Where(x => x.EventoId == eventoId && x.CategoriaId == categoriaId)
                .ToListAsync();

            if (lutas.Count == 0)
                throw new KeyNotFoundException("Não há chave gerada para esta categoria neste evento");

            if (lutas.Any(x => x.Status == "Finalizada"))
                throw new InvalidOperationException(
                    "Não é possível excluir: já existem lutas finalizadas nesta chave");

            _context.Kumites.RemoveRange(lutas);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var kumite = await _context.Kumites.FirstOrDefaultAsync(x => x.Id == id)
                ?? throw new KeyNotFoundException($"Kumite {id} não encontrado");

            if (kumite.Status == "Finalizada")
                throw new InvalidOperationException(
                    "Não é possível excluir uma luta já finalizada");

            var temFaseSeguinte = await _context.Kumites
                .AnyAsync(x => x.EventoId == kumite.EventoId
                            && x.CategoriaId == kumite.CategoriaId
                            && x.Fase > kumite.Fase);

            if (temFaseSeguinte)
                throw new InvalidOperationException(
                    "Não é possível excluir uma luta de fase anterior; exclua a chave inteira");

            _context.Kumites.Remove(kumite);
            await _context.SaveChangesAsync();
        }
    }
}
